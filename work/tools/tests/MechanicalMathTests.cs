using System;
using System.Collections.Generic;
using SPCATIAV4;

internal static class MechanicalMathTests
{
    private static int Passed = 0;
    private static int Failed = 0;

    private static void Check(bool cond, string name)
    {
        if (cond) { Passed++; }
        else { Failed++; Console.WriteLine("FAIL: " + name); }
    }

    private static void CheckClose(double actual, double expected, double tol, string name)
    {
        Check(Math.Abs(actual - expected) <= tol, name + " (got " + actual + ", expected " + expected + ")");
    }

    private static int Main()
    {
        double v;
        // Number parsing: accepts dot and comma, rejects thousands separators and junk
        Check(MeowFoundations.TryParseNumber("2.5", out v) && Math.Abs(v - 2.5) < 1e-9, "Parse 2.5");
        Check(MeowFoundations.TryParseNumber("2,5", out v) && Math.Abs(v - 2.5) < 1e-9, "Parse 2,5");
        Check(MeowFoundations.TryParseNumber(" -12,75 ", out v) && Math.Abs(v + 12.75) < 1e-9, "Parse -12,75");
        Check(MeowFoundations.TryParseNumber(".5", out v) && Math.Abs(v - 0.5) < 1e-9, "Parse .5");
        Check(!MeowFoundations.TryParseNumber("1,234.5", out v), "Reject 1,234.5");
        Check(!MeowFoundations.TryParseNumber("1.234,5", out v), "Reject 1.234,5");
        Check(!MeowFoundations.TryParseNumber("1 000", out v), "Reject 1 000");
        Check(!MeowFoundations.TryParseNumber("abc", out v), "Reject abc");
        Check(!MeowFoundations.TryParseNumber("", out v), "Reject empty");

        int iv;
        Check(MeowFoundations.TryParseInt("20", out iv) && iv == 20, "ParseInt 20");
        Check(!MeowFoundations.TryParseInt("20.5", out iv), "RejectInt 20.5");

        // Gear math
        Check(MechanicalMath.IsIso54Module(2.5), "ISO54 2.5");
        Check(!MechanicalMath.IsIso54Module(2.3), "Non-ISO54 2.3");
        CheckClose(MechanicalMath.MinTeethWithoutUndercut(20.0), 17.097, 0.01, "z_min at 20 deg");
        CheckClose(MechanicalMath.SpurCenterDistance(2.0, 13, 20), 33.0, 1e-9, "Spur CD");
        CheckClose(MechanicalMath.HelicalCenterDistance(2.5, 13, 20, 10.0), 41.886, 0.01, "Helical CD");
        CheckClose(MechanicalMath.BevelPitchAngle1Deg(15, 30, 90.0), 26.565, 0.01, "Bevel delta1 15/30 @90");
        CheckClose(MechanicalMath.BevelConeDistance(2.0, 15, 26.565), 33.541, 0.02, "Bevel cone dist");
        Check(MechanicalMath.SpurContactRatio(2.0, 17, 40, 20.0) > 1.2, "Contact ratio > 1.2");

        // Validation rules
        var gBad = MechanicalMath.ValidateGear(-1, 4, 5, 60, -5, 100);
        Check(gBad.HasErrors && gBad.Errors.Count >= 5, "Invalid gear blocks generation");

        var gWarn = MechanicalMath.ValidateGear(2.3, 13, 20, 0, 15, 0);
        Check(!gWarn.HasErrors && gWarn.Warnings.Count >= 2, "Non-ISO + z=13 warns without blocking");

        var gOk = MechanicalMath.ValidateGear(2.0, 20, 20, 0, 15, 10);
        Check(!gOk.HasErrors && !gOk.HasWarnings, "Standard spur gear clean");

        var bBad = MechanicalMath.ValidateBoltNut(10, 1.5, 60, 6, 20, 30, 12, 8, "Metric");
        Check(bBad.HasErrors && bBad.Errors.Count >= 2, "Bolt thread>length and nutDia mismatch blocked");

        var bWarn = MechanicalMath.ValidateBoltNut(10, 1.5, 55, 6, 40, 25, 10, 8, "Metric");
        Check(!bWarn.HasErrors && bWarn.HasWarnings, "Custom angle warns on Metric");

        // Phase 3 & 4 expanded tests
        var spBad = MechanicalMath.ValidateGear(5, 21, 20, 0, 20, 0, true, 15, 90.0, true);
        Check(spBad.HasErrors, "Spiral bevel beta=0 blocked");
        var spOk = MechanicalMath.ValidateGear(5, 21, 20, 30, 15, 0, true, 15, 90.0, true);
        Check(!spOk.HasErrors, "Spiral bevel beta=30 allowed");
        var intBad = MechanicalMath.ValidateInternalGear(1.5, 20, 20, 15, 10, true, 22);
        Check(intBad.HasErrors, "Internal ring Z<=Z2 blocked");
        var intWarn = MechanicalMath.ValidateInternalGear(1.5, 25, 20, 15, 10, true, 20);
        Check(!intWarn.HasErrors && intWarn.HasWarnings, "Internal ring small Z-Z2 warns");
        var intOk = MechanicalMath.ValidateInternalGear(1.5, 41, 20, 15, 10, true, 20);
        Check(!intOk.HasErrors && !intOk.HasWarnings, "Internal pair 41/20 clean");
        var pairBad = MechanicalMath.ValidateGearPair(2.0, 20, 20, 20, 0, 15, 40);
        Check(pairBad.HasErrors, "Gear pair bore>=root blocked");
        var rackBad = MechanicalMath.ValidateRack(3.0, 1, 15, true, 4);
        Check(rackBad.HasErrors && rackBad.Errors.Count >= 2, "Rack N<2 and Z1<6 blocked");
        var wormBad = MechanicalMath.ValidateWorm(1.25, 2.0, 0.5, 0, 4, -1);
        Check(wormBad.HasErrors && wormBad.Errors.Count >= 4, "Invalid worm blocked");
        var wormOk = MechanicalMath.ValidateWorm(1.25, 25.0, 6.5, 1, 20, 8.3);
        Check(!wormOk.HasErrors && !wormOk.HasWarnings, "Default worm clean");
        var bmOk = MechanicalMath.ValidateBoltNutModule(10, 1.5, 0, 100, 8.376, 10);
        Check(!bmOk.HasErrors && !bmOk.HasWarnings, "M10 bolt & nut minor dia clean");
        var bmBad = MechanicalMath.ValidateBoltNutModule(10, 6.0, 50, 5, 12, -2);
        Check(bmBad.HasErrors && bmBad.Errors.Count >= 5, "Invalid bolt & nut blocked");
        var topBad = MechanicalMath.ValidateThreadOnPart(0, -5);
        Check(topBad.HasErrors && topBad.Errors.Count >= 2, "Invalid thread on part blocked");
        var taperCollapse = MechanicalMath.ValidateBoltNutModule(6, 1.0, 4.8, 34.1, 4.917, 5.0);
        Check(taperCollapse.HasErrors, "Collapsing tapered bolt tip (M6 H=34.1 Ang=4.8) blocked");
        CheckClose(Math.Sin(MechanicalMath.DegToRad(30.0)), 0.5, 1e-12, "sin(30 deg) == 0.5");

        // Naming collision
        var used = new List<string> { "SpurGear_m2_z20_a20", "SpurGear_m2_z20_a20_2" };
        Check(MeowFoundations.BuildUniqueName("SpurGear_m2_z20_a20", used) == "SpurGear_m2_z20_a20_3", "Unique name suffix");

        Console.WriteLine("UNIT TESTS: Passed=" + Passed + " Failed=" + Failed);
        return Failed == 0 ? 0 : 1;
    }
}
