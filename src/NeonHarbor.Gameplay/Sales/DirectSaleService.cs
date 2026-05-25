using System;
using System.Collections.Generic;
using NeonHarbor.Gameplay.Customers;

namespace NeonHarbor.Gameplay.Sales
{
    public sealed class DirectSaleService
    {
        public const double AcceptanceThreshold = 0.5;

        public double CalculateAcceptanceScore(CustomerDefinition customer, CustomerState state, DirectSaleOffer offer)
        {
            double baseTrust = 0.20;
            double relationshipBonus = CustomerMath.Clamp01(state.Relationship) * 0.35;
            double favoriteEffectBonus = CountMatchedFavoriteEffects(customer, offer) * 0.10;
            if (favoriteEffectBonus > 0.20)
            {
                favoriteEffectBonus = 0.20;
            }

            double qualityBonus = (int)offer.Quality >= (int)customer.Standard ? 0.20 : 0.0;
            double productAffinityBonus = GetProductAffinity(customer, offer.ProductId) * 0.20;
            double priceMarkupPenalty = CalculatePriceMarkupPenalty(offer);
            double currentRiskPenalty = offer.CurrentRisk * 0.20;

            return CustomerMath.Clamp01(
                baseTrust
                + relationshipBonus
                + favoriteEffectBonus
                + qualityBonus
                + productAffinityBonus
                - priceMarkupPenalty
                - currentRiskPenalty);
        }

        public DirectSaleResult ResolveOffer(
            CustomerDefinition customer,
            CustomerState state,
            DirectSaleOffer offer,
            double acceptanceRoll,
            double policeRoll)
        {
            double score = CalculateAcceptanceScore(customer, state, offer);
            bool accepted = CustomerMath.Clamp01(acceptanceRoll) <= score && score >= AcceptanceThreshold;

            if (!accepted)
            {
                return RejectSale(customer, state, "offer_rejected", score, policeRoll);
            }

            int qualityAboveStandard = Math.Max(0, (int)offer.Quality - (int)customer.Standard);
            double favoriteBonus = CountMatchedFavoriteEffects(customer, offer) * 0.01;
            double relationshipDelta = 0.05 + qualityAboveStandard * 0.02 + favoriteBonus;
            double dependenceDelta = 0.04 * offer.DependencePotential;
            state.AddRelationship(relationshipDelta);
            state.AddDependence(dependenceDelta);

            return new DirectSaleResult(
                true,
                score,
                offer.AskingUnitPrice,
                Math.Max(1, offer.AskingUnitPrice / 10),
                relationshipDelta,
                dependenceDelta,
                false,
                "accepted");
        }

        public DirectSaleResult RejectSale(
            CustomerDefinition customer,
            CustomerState state,
            string reason,
            double acceptanceScore,
            double policeRoll)
        {
            double relationshipDelta = -0.03;
            state.AddRelationship(relationshipDelta);
            bool policeCalled = ShouldCallPolice(customer, policeRoll);

            return new DirectSaleResult(
                false,
                CustomerMath.Clamp01(acceptanceScore),
                0,
                0,
                relationshipDelta,
                0.0,
                policeCalled,
                reason);
        }

        public bool ShouldCallPolice(CustomerDefinition customer, double roll)
        {
            return CustomerMath.Clamp01(roll) < customer.CallPoliceChance;
        }

        private static double GetProductAffinity(CustomerDefinition customer, string productId)
        {
            double affinity;
            if (customer.ProductAffinities.TryGetValue(productId, out affinity))
            {
                return affinity;
            }

            return 0.0;
        }

        private static int CountMatchedFavoriteEffects(CustomerDefinition customer, DirectSaleOffer offer)
        {
            var effects = new HashSet<string>(offer.EffectIds);
            int matches = 0;
            foreach (string favoriteEffectId in customer.FavoriteEffectIds)
            {
                if (effects.Contains(favoriteEffectId))
                {
                    matches++;
                }
            }

            return matches;
        }

        private static double CalculatePriceMarkupPenalty(DirectSaleOffer offer)
        {
            if (offer.AskingUnitPrice <= offer.SuggestedUnitPrice)
            {
                return 0.0;
            }

            double markup = (double)(offer.AskingUnitPrice - offer.SuggestedUnitPrice) / offer.SuggestedUnitPrice;
            return markup * 0.35;
        }
    }
}
