using System;
using System.Collections.Generic;
using NeonHarbor.Tests;

namespace NeonHarbor.EconomyHarness
{
    internal static class EconomyHarnessProgram
    {
        private delegate void TestCase();

        public static int Main()
        {
            List<KeyValuePair<string, TestCase>> tests = new List<KeyValuePair<string, TestCase>>();
            tests.Add(new KeyValuePair<string, TestCase>("DepositsRespectWeeklyCapAndWithdrawalsDoNotReduceCap", MoneyEconomyTests.DepositsRespectWeeklyCapAndWithdrawalsDoNotReduceCap));
            tests.Add(new KeyValuePair<string, TestCase>("CapResetsOnNewWeek", MoneyEconomyTests.CapResetsOnNewWeek));
            tests.Add(new KeyValuePair<string, TestCase>("LaunderingStartAndComplete", MoneyEconomyTests.LaunderingStartAndComplete));
            tests.Add(new KeyValuePair<string, TestCase>("InsufficientCashCannotDepositOrLaunder", MoneyEconomyTests.InsufficientCashCannotDepositOrLaunder));
            tests.Add(new KeyValuePair<string, TestCase>("LaunderingCapacityIsEnforcedAcrossQueue", MoneyEconomyTests.LaunderingCapacityIsEnforcedAcrossQueue));
            tests.Add(new KeyValuePair<string, TestCase>("NetWorthIncludesInventoryPropertyBusinessValues", MoneyEconomyTests.NetWorthIncludesInventoryPropertyBusinessValues));
            tests.Add(new KeyValuePair<string, TestCase>("DebugCommandsSetCashAndAccount", MoneyEconomyTests.DebugCommandsSetCashAndAccount));
            tests.Add(new KeyValuePair<string, TestCase>("QualityMappingMapsNearestTier", ProductSystemTests.QualityMappingMapsNearestTier));
            tests.Add(new KeyValuePair<string, TestCase>("ValueCalculationUsesBaseEffectsQualityAndMultipliers", ProductSystemTests.ValueCalculationUsesBaseEffectsQualityAndMultipliers));
            tests.Add(new KeyValuePair<string, TestCase>("PackageAndUnpackagePreserveQuantities", ProductSystemTests.PackageAndUnpackagePreserveQuantities));
            tests.Add(new KeyValuePair<string, TestCase>("PackageMetadataPreservesVariantEffectsQualityAndHistory", ProductSystemTests.PackageMetadataPreservesVariantEffectsQualityAndHistory));
            tests.Add(new KeyValuePair<string, TestCase>("SpawnProductDebugCommandCreatesExpectedInstance", ProductSystemTests.SpawnProductDebugCommandCreatesExpectedInstance));

            int failures = 0;
            foreach (KeyValuePair<string, TestCase> test in tests)
            {
                try
                {
                    test.Value();
                    Console.WriteLine("PASS " + test.Key);
                }
                catch (Exception ex)
                {
                    failures++;
                    Console.WriteLine("FAIL " + test.Key);
                    Console.WriteLine(ex.GetType().Name + ": " + ex.Message);
                }
            }

            Console.WriteLine("Tests run: " + tests.Count + ", Failures: " + failures);
            return failures == 0 ? 0 : 1;
        }
    }
}
