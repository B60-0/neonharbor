using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Gameplay.Shared;

namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalFactionService
    {
        private readonly RivalFactionDefinition _definition;
        private readonly Dictionary<string, int> _districtInfluence;
        private RivalState _state;
        private RivalTributeOfferSnapshot? _activeTributeOffer;
        private string? _truceDistrictId;
        private int? _tributeDeadlineMinute;
        private int? _defeatedAtMinute;

        public RivalFactionService(RivalFactionDefinition? definition = null, RivalFactionSnapshot? snapshot = null)
        {
            _definition = definition ?? RivalFactionDefinition.BlacklightSyndicate();
            _districtInfluence = new Dictionary<string, int>(StringComparer.Ordinal);
            _state = RivalState.Dormant;

            if (snapshot != null)
            {
                Load(snapshot);
            }
        }

        public string RivalId
        {
            get { return _definition.RivalId; }
        }

        public RivalState State
        {
            get { return _state; }
        }

        public RivalTributeOfferSnapshot? ActiveTributeOffer
        {
            get { return _activeTributeOffer; }
        }

        public int? TributeDeadlineMinute
        {
            get { return _tributeDeadlineMinute; }
        }

        public IReadOnlyDictionary<string, int> DistrictInfluence
        {
            get { return _districtInfluence; }
        }

        public RivalFactionSnapshot ToSnapshot()
        {
            var snapshot = new RivalFactionSnapshot
            {
                SchemaVersion = 1,
                RivalId = _definition.RivalId,
                State = _state.ToString(),
                ActiveTributeOffer = CopyOffer(_activeTributeOffer),
                TruceDistrictId = _truceDistrictId,
                TributeDeadlineMinute = _tributeDeadlineMinute,
                DefeatedAtMinute = _defeatedAtMinute
            };

            foreach (KeyValuePair<string, int> pair in _districtInfluence.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                snapshot.DistrictInfluence.Add(new RivalDistrictInfluenceSnapshot(pair.Key, pair.Value));
            }

            return snapshot;
        }

        public void EnsureDistrict(string districtId, int startingInfluence)
        {
            districtId = StableId.Require(districtId, "districtId");
            if (!_districtInfluence.ContainsKey(districtId))
            {
                _districtInfluence[districtId] = ClampInfluence(startingInfluence);
                PromoteFromInfluence(_districtInfluence[districtId]);
            }
        }

        public int GetInfluence(string districtId)
        {
            districtId = StableId.Require(districtId, "districtId");
            return _districtInfluence.TryGetValue(districtId, out int influence) ? influence : 0;
        }

        public RivalActionResult SetStateForDebug(RivalState state, int currentMinute)
        {
            _state = state;
            if (state == RivalState.Defeated)
            {
                _activeTributeOffer = null;
                _truceDistrictId = null;
                _tributeDeadlineMinute = null;
                _defeatedAtMinute = currentMinute;
            }

            return RivalActionResult.Ok();
        }

        public RivalActionResult SetInfluenceForDebug(string districtId, int influence)
        {
            return SetInfluence(districtId, influence, RivalInfluenceChangeReason.DebugSet, 0);
        }

        public RivalActionResult IncreaseInfluence(string districtId, int amount, RivalInfluenceChangeReason reason, int currentMinute)
        {
            if (amount <= 0)
            {
                return RivalActionResult.Fail("influence_amount_must_be_positive");
            }

            return ChangeInfluence(districtId, amount, reason, currentMinute);
        }

        public RivalActionResult ReduceInfluence(string districtId, int amount, RivalInfluenceChangeReason reason, int currentMinute)
        {
            if (amount <= 0)
            {
                return RivalActionResult.Fail("influence_amount_must_be_positive");
            }

            return ChangeInfluence(districtId, -amount, reason, currentMinute);
        }

        public RivalActionResult RecordCustomerUnlocked(string districtId, string customerId, int currentMinute)
        {
            StableId.Require(customerId, "customerId");
            return ReduceInfluence(districtId, _definition.Tuning.CustomerUnlockInfluenceReduction, RivalInfluenceChangeReason.CustomerUnlocked, currentMinute);
        }

        public RivalActionResult RecordGraffiti(string districtId, string graffitiZoneId, int currentMinute)
        {
            StableId.Require(graffitiZoneId, "graffitiZoneId");
            return ReduceInfluence(districtId, _definition.Tuning.GraffitiInfluenceReduction, RivalInfluenceChangeReason.Graffiti, currentMinute);
        }

        public RivalActionResult RecordGoonDefeated(string districtId, string encounterId, int currentMinute)
        {
            StableId.Require(encounterId, "encounterId");
            RivalActionResult result = ReduceInfluence(districtId, _definition.Tuning.GoonDefeatInfluenceReduction, RivalInfluenceChangeReason.GoonDefeated, currentMinute);
            if (!result.Success)
            {
                return result;
            }

            RivalActionResult defeatResult = TryDeclareDefeated(currentMinute);
            if (!defeatResult.Success)
            {
                return result;
            }

            return RivalActionResult.Ok(result.Events.Concat(defeatResult.Events));
        }

        public IReadOnlyList<RivalDealerAssignment> SelectRivalDealerTargets(IEnumerable<RivalCustomerOpportunity> opportunities, int seed)
        {
            if (opportunities == null)
            {
                throw new ArgumentNullException("opportunities");
            }

            if (!RivalDealersCanCompete())
            {
                return Array.Empty<RivalDealerAssignment>();
            }

            var assignments = new List<RivalDealerAssignment>();
            foreach (RivalCustomerOpportunity opportunity in opportunities.OrderBy(opportunity => Score(opportunity.CustomerId, seed)))
            {
                if (opportunity.IsUnlocked || opportunity.IsAssignedToBroker)
                {
                    continue;
                }

                int influence = GetInfluence(opportunity.DistrictId);
                if (influence <= 0)
                {
                    continue;
                }

                string districtToken = ToStableToken(opportunity.DistrictId);
                string dealerId = "rival_dealer.blacklight_" + districtToken;
                assignments.Add(new RivalDealerAssignment(dealerId, opportunity.DistrictId, opportunity.CustomerId, influence));
            }

            return assignments.AsReadOnly();
        }

        public RivalActionResult RecordRivalDealerSale(string districtId, string customerId, int currentMinute)
        {
            StableId.Require(customerId, "customerId");
            if (!RivalDealersCanCompete())
            {
                return RivalActionResult.Fail("rival_dealer_competition_restricted");
            }

            RivalActionResult influence = IncreaseInfluence(districtId, _definition.Tuning.RivalDealerInfluenceGain, RivalInfluenceChangeReason.RivalDealerSale, currentMinute);
            if (!influence.Success)
            {
                return influence;
            }

            RivalEventInstance competition = CreateEvent(
                RivalEventKind.RivalDealerCompetition,
                districtId,
                customerId,
                currentMinute,
                null,
                0,
                GetInfluence(districtId),
                0,
                "Blacklight dealer sold to an unclaimed customer.");

            return RivalActionResult.Ok(influence.Events.Concat(new[] { competition }));
        }

        public RivalActionResult TryCreateTruceOffer(string districtId, int currentMinute, int? tributeAmount = null)
        {
            districtId = StableId.Require(districtId, "districtId");
            if (_state == RivalState.Defeated)
            {
                return RivalActionResult.Fail("rival_defeated");
            }

            if (_state == RivalState.Truced)
            {
                return RivalActionResult.Fail("truce_already_active");
            }

            int influence = GetInfluence(districtId);
            if (influence < _definition.Tuning.OfferInfluenceThreshold)
            {
                return RivalActionResult.Fail("influence_below_offer_threshold");
            }

            int amount = tributeAmount ?? _definition.Tuning.DefaultTributeAmount;
            if (amount <= 0)
            {
                return RivalActionResult.Fail("tribute_amount_must_be_positive");
            }

            _state = RivalState.OfferMade;
            _activeTributeOffer = new RivalTributeOfferSnapshot
            {
                DistrictId = districtId,
                TributeAmount = amount,
                OfferDeadlineMinute = currentMinute + _definition.Tuning.TruceOfferWindowMinutes
            };

            var offerEvent = CreateEvent(
                RivalEventKind.TruceTributeOffer,
                districtId,
                null,
                currentMinute,
                _activeTributeOffer.OfferDeadlineMinute,
                amount,
                influence,
                0,
                "Blacklight Syndicate offers a temporary truce for tribute.");

            return RivalActionResult.Ok(offerEvent);
        }

        public RivalActionResult AcceptTruce(int currentMinute, int paidAmount)
        {
            if (_state != RivalState.OfferMade || _activeTributeOffer == null)
            {
                return RivalActionResult.Fail("no_active_truce_offer");
            }

            if (currentMinute >= _activeTributeOffer.OfferDeadlineMinute)
            {
                return RivalActionResult.Fail("truce_offer_expired");
            }

            if (paidAmount < _activeTributeOffer.TributeAmount)
            {
                return RivalActionResult.Fail("tribute_payment_too_low");
            }

            _state = RivalState.Truced;
            _truceDistrictId = _activeTributeOffer.DistrictId;
            _tributeDeadlineMinute = currentMinute + _definition.Tuning.TributePeriodMinutes;
            RivalEventInstance paid = CreateEvent(
                RivalEventKind.TributePaid,
                _truceDistrictId,
                null,
                currentMinute,
                _tributeDeadlineMinute,
                _activeTributeOffer.TributeAmount,
                GetInfluence(_truceDistrictId),
                0,
                "Blacklight Syndicate truce activated after tribute.");
            _activeTributeOffer = null;
            return RivalActionResult.Ok(paid);
        }

        public RivalActionResult RejectTruce(int currentMinute)
        {
            if (_state != RivalState.OfferMade || _activeTributeOffer == null)
            {
                return RivalActionResult.Fail("no_active_truce_offer");
            }

            string districtId = _activeTributeOffer.DistrictId;
            _activeTributeOffer = null;
            _state = RivalState.Hostile;
            return RivalActionResult.Ok(CreateDeadlineMissedEvent(districtId, currentMinute));
        }

        public RivalActionResult PayTribute(int currentMinute, int paidAmount)
        {
            if (_state != RivalState.Truced || string.IsNullOrWhiteSpace(_truceDistrictId) || !_tributeDeadlineMinute.HasValue)
            {
                return RivalActionResult.Fail("no_active_truce");
            }

            if (currentMinute >= _tributeDeadlineMinute.Value)
            {
                return RivalActionResult.Fail("tribute_deadline_expired");
            }

            if (paidAmount < _definition.Tuning.DefaultTributeAmount)
            {
                return RivalActionResult.Fail("tribute_payment_too_low");
            }

            _tributeDeadlineMinute = currentMinute + _definition.Tuning.TributePeriodMinutes;
            return RivalActionResult.Ok(CreateEvent(
                RivalEventKind.TributePaid,
                _truceDistrictId,
                null,
                currentMinute,
                _tributeDeadlineMinute,
                paidAmount,
                GetInfluence(_truceDistrictId),
                0,
                "Blacklight Syndicate tribute deadline extended."));
        }

        public RivalActionResult AdvanceTime(int currentMinute)
        {
            if (_state == RivalState.OfferMade && _activeTributeOffer != null && currentMinute >= _activeTributeOffer.OfferDeadlineMinute)
            {
                string districtId = _activeTributeOffer.DistrictId;
                _activeTributeOffer = null;
                _state = RivalState.Hostile;
                IncreaseInfluence(districtId, _definition.Tuning.MissedTributeInfluenceGain, RivalInfluenceChangeReason.TributeMissed, currentMinute);
                return RivalActionResult.Ok(CreateDeadlineMissedEvent(districtId, currentMinute));
            }

            if (_state == RivalState.Truced && _tributeDeadlineMinute.HasValue && currentMinute >= _tributeDeadlineMinute.Value)
            {
                string districtId = string.IsNullOrWhiteSpace(_truceDistrictId) ? GetHighestInfluenceDistrict() : _truceDistrictId!;
                _state = RivalState.Hostile;
                _tributeDeadlineMinute = null;
                _truceDistrictId = null;
                IncreaseInfluence(districtId, _definition.Tuning.MissedTributeInfluenceGain, RivalInfluenceChangeReason.TributeMissed, currentMinute);
                return RivalActionResult.Ok(CreateDeadlineMissedEvent(districtId, currentMinute));
            }

            return RivalActionResult.Ok();
        }

        public IReadOnlyList<RivalEventInstance> GenerateHostileEvents(RivalEventGenerationRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            if (_state != RivalState.Hostile)
            {
                return Array.Empty<RivalEventInstance>();
            }

            int influence = GetInfluence(request.DistrictId);
            var events = new List<RivalEventInstance>();

            if (influence >= _definition.Tuning.GoonAmbushInfluenceThreshold)
            {
                events.Add(CreateEvent(
                    RivalEventKind.GoonAmbush,
                    request.DistrictId,
                    null,
                    request.CurrentMinute + 30 + Score(request.DistrictId, request.Seed) % 30,
                    null,
                    0,
                    influence,
                    request.Seed,
                    "Blacklight goons prepare a placeholder ambush encounter."));
            }

            if (request.BrokerId != null && influence >= _definition.Tuning.BrokerAttackInfluenceThreshold)
            {
                events.Add(CreateEvent(
                    RivalEventKind.BrokerAttack,
                    request.DistrictId,
                    request.BrokerId,
                    request.CurrentMinute + 45 + Score(request.BrokerId, request.Seed) % 30,
                    null,
                    0,
                    influence,
                    request.Seed,
                    "Blacklight pressure targets a broker operation."));
            }

            if (request.DeadDropId != null && influence >= _definition.Tuning.StolenDeadDropInfluenceThreshold)
            {
                events.Add(CreateEvent(
                    RivalEventKind.StolenDeadDrop,
                    request.DistrictId,
                    request.DeadDropId,
                    request.CurrentMinute + 20 + Score(request.DeadDropId, request.Seed) % 20,
                    null,
                    0,
                    influence,
                    request.Seed,
                    "Blacklight scouts mark a fictional dead drop for theft."));
            }

            return events.AsReadOnly();
        }

        public RivalActionResult TryDeclareDefeated(int currentMinute)
        {
            if (_state == RivalState.Defeated)
            {
                return RivalActionResult.Fail("rival_already_defeated");
            }

            if (_state == RivalState.Dormant)
            {
                return RivalActionResult.Fail("rival_not_active");
            }

            if (_districtInfluence.Count == 0 || _districtInfluence.Values.Any(influence => influence > 0))
            {
                return RivalActionResult.Fail("rival_influence_remains");
            }

            _state = RivalState.Defeated;
            _activeTributeOffer = null;
            _truceDistrictId = null;
            _tributeDeadlineMinute = null;
            _defeatedAtMinute = currentMinute;

            return RivalActionResult.Ok(CreateEvent(
                RivalEventKind.Defeated,
                GetHighestInfluenceDistrict(),
                null,
                currentMinute,
                null,
                0,
                0,
                0,
                "Blacklight Syndicate influence has been broken."));
        }

        private RivalActionResult SetInfluence(string districtId, int influence, RivalInfluenceChangeReason reason, int currentMinute)
        {
            districtId = StableId.Require(districtId, "districtId");
            if (_state == RivalState.Defeated)
            {
                return RivalActionResult.Fail("rival_defeated");
            }

            int clamped = ClampInfluence(influence);
            _districtInfluence[districtId] = clamped;
            PromoteFromInfluence(clamped);
            return RivalActionResult.Ok(CreateInfluenceEvent(districtId, clamped, reason, currentMinute));
        }

        private RivalActionResult ChangeInfluence(string districtId, int delta, RivalInfluenceChangeReason reason, int currentMinute)
        {
            districtId = StableId.Require(districtId, "districtId");
            if (_state == RivalState.Defeated)
            {
                return RivalActionResult.Fail("rival_defeated");
            }

            if (_state == RivalState.Truced && delta > 0)
            {
                return RivalActionResult.Fail("truce_blocks_influence_gain");
            }

            int current = GetInfluence(districtId);
            int next = ClampInfluence(current + delta);
            _districtInfluence[districtId] = next;
            PromoteFromInfluence(next);
            return RivalActionResult.Ok(CreateInfluenceEvent(districtId, next, reason, currentMinute));
        }

        private bool RivalDealersCanCompete()
        {
            return _state == RivalState.Watching || _state == RivalState.OfferMade || _state == RivalState.Hostile;
        }

        private void PromoteFromInfluence(int influence)
        {
            if (_state == RivalState.Defeated || _state == RivalState.OfferMade || _state == RivalState.Truced)
            {
                return;
            }

            if (influence >= _definition.Tuning.HostileInfluenceThreshold)
            {
                _state = RivalState.Hostile;
            }
            else if (influence >= _definition.Tuning.WatchingInfluenceThreshold && _state == RivalState.Dormant)
            {
                _state = RivalState.Watching;
            }
        }

        private void Load(RivalFactionSnapshot snapshot)
        {
            if (snapshot.RivalId != _definition.RivalId)
            {
                throw new ArgumentException("Snapshot rival ID does not match the service definition.", "snapshot");
            }

            _state = snapshot.ParseState();
            _activeTributeOffer = CopyOffer(snapshot.ActiveTributeOffer);
            _truceDistrictId = string.IsNullOrWhiteSpace(snapshot.TruceDistrictId) ? null : StableId.Require(snapshot.TruceDistrictId, "TruceDistrictId");
            _tributeDeadlineMinute = snapshot.TributeDeadlineMinute;
            _defeatedAtMinute = snapshot.DefeatedAtMinute;
            _districtInfluence.Clear();

            foreach (RivalDistrictInfluenceSnapshot influence in snapshot.DistrictInfluence)
            {
                _districtInfluence[influence.DistrictId] = ClampInfluence(influence.Influence);
            }
        }

        private RivalEventInstance CreateInfluenceEvent(string districtId, int influence, RivalInfluenceChangeReason reason, int currentMinute)
        {
            return CreateEvent(
                RivalEventKind.InfluenceChanged,
                districtId,
                null,
                currentMinute,
                null,
                0,
                influence,
                0,
                "Blacklight influence changed because of " + reason + ".");
        }

        private RivalEventInstance CreateDeadlineMissedEvent(string districtId, int currentMinute)
        {
            return CreateEvent(
                RivalEventKind.TributeDeadlineMissed,
                districtId,
                null,
                currentMinute,
                null,
                0,
                GetInfluence(districtId),
                0,
                "Blacklight Syndicate tribute deadline was missed.");
        }

        private RivalEventInstance CreateEvent(
            RivalEventKind kind,
            string districtId,
            string? targetId,
            int scheduledMinute,
            int? deadlineMinute,
            int tributeAmount,
            int influenceAtGeneration,
            int seed,
            string summary)
        {
            string eventId = "rival_event.generated.blacklight_" + ToStableToken(kind.ToString()) + "." + ToStableToken(districtId) + "." + scheduledMinute;
            return new RivalEventInstance(eventId, kind, districtId, targetId, scheduledMinute, deadlineMinute, tributeAmount, influenceAtGeneration, seed, summary);
        }

        private string GetHighestInfluenceDistrict()
        {
            if (_districtInfluence.Count == 0)
            {
                return "district.unassigned";
            }

            return _districtInfluence
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key, StringComparer.Ordinal)
                .First()
                .Key;
        }

        private static RivalTributeOfferSnapshot? CopyOffer(RivalTributeOfferSnapshot? offer)
        {
            if (offer == null)
            {
                return null;
            }

            return new RivalTributeOfferSnapshot
            {
                DistrictId = offer.DistrictId,
                TributeAmount = offer.TributeAmount,
                OfferDeadlineMinute = offer.OfferDeadlineMinute
            };
        }

        private static int ClampInfluence(int influence)
        {
            return Math.Max(0, Math.Min(RivalTuning.MaxInfluence, influence));
        }

        private static int Score(string value, int seed)
        {
            unchecked
            {
                int hash = seed == 0 ? 17 : seed;
                for (int index = 0; index < value.Length; index++)
                {
                    hash = hash * 31 + value[index];
                }

                return hash == int.MinValue ? 0 : Math.Abs(hash);
            }
        }

        private static string ToStableToken(string value)
        {
            var chars = new char[value.Length];
            for (int index = 0; index < value.Length; index++)
            {
                char current = char.ToLowerInvariant(value[index]);
                chars[index] = current >= 'a' && current <= 'z' || current >= '0' && current <= '9' || current == '_' || current == '.' || current == '-'
                    ? current
                    : '_';
            }

            return new string(chars);
        }
    }
}
