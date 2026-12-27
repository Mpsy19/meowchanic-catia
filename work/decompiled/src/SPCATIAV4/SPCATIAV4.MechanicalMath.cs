using System;
using System.Collections.Generic;

namespace SPCATIAV4
{
    /// <summary>
    /// Pure (CATIA-free) mechanical engineering math &amp; validation library (Phase 2.5).
    /// Unit-tested independently of CATIA COM.
    /// </summary>
    internal static class MechanicalMath
    {
        // ISO 54 Series I preferred metric modules (mm)
        private static readonly double[] Iso54Modules = new double[]
        {
            0.5, 0.6, 0.8, 1.0, 1.25, 1.5, 2.0, 2.5, 3.0, 4.0, 5.0, 6.0, 8.0, 10.0, 12.0, 16.0, 20.0, 25.0
        };

        public static double DegToRad(double deg) { return deg * Math.PI / 180.0; }
        public static double RadToDeg(double rad) { return rad * 180.0 / Math.PI; }

        public static bool IsIso54Module(double m)
        {
            for (int i = 0; i < Iso54Modules.Length; i++)
            {
                if (Math.Abs(m - Iso54Modules[i]) < 1e-6) return true;
            }
            return false;
        }

        // Spur / Helical geometry
        public static double MinTeethWithoutUndercut(double pressureAngleDeg)
        {
            double s = Math.Sin(DegToRad(pressureAngleDeg));
            return 2.0 / (s * s);
        }

        public static double VirtualTeethHelical(int z, double helixAngleDeg)
        {
            double c = Math.Cos(DegToRad(helixAngleDeg));
            return z / (c * c * c);
        }

        public static double VirtualTeethBevel(int z, double pitchAngleDeg)
        {
            return z / Math.Cos(DegToRad(pitchAngleDeg));
        }

        public static double SpurCenterDistance(double m, int z1, int z2)
        {
            return m * (z1 + z2) / 2.0;
        }

        public static double HelicalCenterDistance(double mn, int z1, int z2, double helixAngleDeg)
        {
            return mn * (z1 + z2) / (2.0 * Math.Cos(DegToRad(helixAngleDeg)));
        }

        public static double BevelPitchAngle1Deg(int z1, int z2, double shaftAngleDeg)
        {
            double sigma = DegToRad(shaftAngleDeg);
            return RadToDeg(Math.Atan2(Math.Sin(sigma), ((double)z2 / z1) + Math.Cos(sigma)));
        }

        public static double BevelConeDistance(double m, int z1, double pitchAngle1Deg)
        {
            return (m * z1) / (2.0 * Math.Sin(DegToRad(pitchAngle1Deg)));
        }

        /// <summary>
        /// Standard transverse contact ratio (epsilon_alpha) for a full-depth external spur pair.
        /// </summary>
        public static double SpurContactRatio(double m, int z1, int z2, double pressureAngleDeg)
        {
            double alpha = DegToRad(pressureAngleDeg);
            double rp1 = 0.5 * m * z1;
            double rp2 = 0.5 * m * z2;
            double ra1 = rp1 + m;
            double ra2 = rp2 + m;
            double rb1 = rp1 * Math.Cos(alpha);
            double rb2 = rp2 * Math.Cos(alpha);
            double a = rp1 + rp2;
            double pb = Math.PI * m * Math.Cos(alpha);
            double t1 = Math.Sqrt(Math.Max(0.0, ra1 * ra1 - rb1 * rb1));
            double t2 = Math.Sqrt(Math.Max(0.0, ra2 * ra2 - rb2 * rb2));
            return (t1 + t2 - a * Math.Sin(alpha)) / pb;
        }

        public static double ExpectedThreadAngleDeg(string threadType)
        {
            if (string.IsNullOrWhiteSpace(threadType)) return 60.0;
            string t = threadType.ToLowerInvariant();
            if (t.Contains("whitworth") || t.Contains("bsw") || t.Contains("bsp")) return 55.0;
            if (t.Contains("trapez") || t.Contains("tr ")) return 30.0;
            if (t.Contains("acme")) return 29.0;
            return 60.0; // ISO Metric default
        }

        public static MeowFoundations.ValidationResult ValidateGear(
            double m, int z, double alphaDeg, double betaDeg, double faceWidth, double boreDia,
            bool isBevel = false, int z2 = 0, double shaftAngleDeg = 90.0, bool isSpiralBevel = false)
        {
            MeowFoundations.ValidationResult r = new MeowFoundations.ValidationResult();
            if (m <= 0.0) r.Error("Module (m) must be > 0.");
            else if (!IsIso54Module(m)) r.Warn("Module " + m + " is not an ISO 54 Series I preferred value.");

            if (z < 6) r.Error("Tooth count (z) must be an integer >= 6.");
            if (alphaDeg < 10.0 || alphaDeg > 30.0) r.Error("Pressure angle (alpha) must be between 10 and 30 deg.");
            else if (Math.Abs(alphaDeg - 20.0) > 1e-3) r.Warn("Pressure angle " + alphaDeg + " deg differs from standard 20 deg.");

            if (isSpiralBevel && betaDeg <= 0.0) r.Error("Spiral angle (beta) must be > 0 and <= 45 deg (use straight Bevel Gear for 0 deg).");
            else if (betaDeg < 0.0 || betaDeg > 45.0) r.Error("Helix/spiral angle must be between 0 and 45 deg.");
            else if (isSpiralBevel && (betaDeg < 25.0 || betaDeg > 40.0)) r.Warn("Spiral angle " + betaDeg + " deg is outside typical 25-40 deg range.");
            else if (!isSpiralBevel && betaDeg > 30.0) r.Warn("Helix angle " + betaDeg + " deg is above recommended 30 deg.");

            if (isBevel && (shaftAngleDeg < 30.0 || shaftAngleDeg > 150.0)) r.Error("Bevel shaft angle must be between 30 and 150 deg.");
            else if (isBevel && Math.Abs(shaftAngleDeg - 90.0) > 1e-3) r.Warn("Bevel shaft angle " + shaftAngleDeg + " deg differs from standard 90 deg.");

            if (faceWidth <= 0.0) r.Error("Face width (b) must be > 0.");

            if (m > 0.0 && z >= 6 && alphaDeg >= 10.0 && alphaDeg <= 30.0)
            {
                double zMin = MinTeethWithoutUndercut(alphaDeg);
                double zv = z;
                double rootDia = m * (z - 2.5);
                if (isBevel && z2 >= 6 && shaftAngleDeg >= 30.0 && shaftAngleDeg <= 150.0)
                {
                    double delta1 = BevelPitchAngle1Deg(z, z2, shaftAngleDeg);
                    double coneR = BevelConeDistance(m, z, delta1);
                    zv = VirtualTeethBevel(z, delta1);
                    double maxB = Math.Min(coneR / 3.0, 10.0 * m);
                    if (faceWidth > maxB) r.Warn("Bevel face width exceeds min(R/3, 10*m) = " + maxB.ToString("0.##") + " mm.");
                }
                else if (betaDeg > 0.0 && betaDeg <= 45.0)
                {
                    zv = VirtualTeethHelical(z, betaDeg);
                }

                if (zv < zMin)
                {
                    r.Warn("Undercut risk: virtual teeth (" + zv.ToString("0.#") + ") < minimum (" + zMin.ToString("0.#") + ").");
                }
                if (boreDia > 0.0)
                {
                    if (boreDia >= rootDia) r.Error("Bore diameter (" + boreDia + ") reaches or exceeds root diameter (" + rootDia.ToString("0.##") + ").");
                    else if ((rootDia - boreDia) / 2.0 < 1.5 * m) r.Warn("Thin rim warning: radial wall thickness < 1.5*m.");
                }
                else if (boreDia < 0.0)
                {
                    r.Error("Bore diameter cannot be negative.");
                }
            }
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateGearPair(
            double m, int z1, int z2, double alphaDeg, double betaDeg, double faceWidth, double boreDia,
            bool isBevel = false, double shaftAngleDeg = 90.0, bool isSpiralBevel = false)
        {
            MeowFoundations.ValidationResult r = ValidateGear(m, z1, alphaDeg, betaDeg, faceWidth, boreDia, isBevel, z2, shaftAngleDeg, isSpiralBevel);
            if (z2 < 6) r.Error("Driven gear tooth count (z2) must be an integer >= 6.");
            if (m > 0.0 && z1 >= 6 && z2 >= 6 && alphaDeg >= 10.0 && alphaDeg <= 30.0)
            {
                if (!isBevel)
                {
                    double eps = SpurContactRatio(m, z1, z2, alphaDeg);
                    if (eps < 1.2) r.Warn("Transverse contact ratio (" + eps.ToString("0.00") + ") is below 1.2.");
                    double rootDia2 = m * (z2 - 2.5);
                    if (boreDia >= rootDia2) r.Error("Bore diameter (" + boreDia + ") reaches or exceeds gear 2 root diameter (" + rootDia2.ToString("0.##") + ").");
                }
                double zMin = MinTeethWithoutUndercut(alphaDeg);
                double zv2 = isBevel && shaftAngleDeg >= 30.0 && shaftAngleDeg <= 150.0
                    ? VirtualTeethBevel(z2, shaftAngleDeg - BevelPitchAngle1Deg(z1, z2, shaftAngleDeg))
                    : (betaDeg > 0.0 && betaDeg <= 45.0 ? VirtualTeethHelical(z2, betaDeg) : z2);
                if (zv2 < zMin) r.Warn("Gear 2 undercut risk: virtual teeth (" + zv2.ToString("0.#") + ") < minimum (" + zMin.ToString("0.#") + ").");
            }
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateInternalGear(
            double m, int zRing, double alphaDeg, double faceWidth, double outerRimThick, bool pair, int zPinion)
        {
            MeowFoundations.ValidationResult r = new MeowFoundations.ValidationResult();
            if (m <= 0.0) r.Error("Module (m) must be > 0.");
            else if (!IsIso54Module(m)) r.Warn("Module " + m + " is not an ISO 54 Series I preferred value.");
            if (zRing < 12) r.Error("Internal ring gear tooth count (Z) must be an integer >= 12.");
            if (alphaDeg < 10.0 || alphaDeg > 30.0) r.Error("Pressure angle (alpha) must be between 10 and 30 deg.");
            else if (Math.Abs(alphaDeg - 20.0) > 1e-3) r.Warn("Pressure angle " + alphaDeg + " deg differs from standard 20 deg.");
            if (faceWidth <= 0.0) r.Error("Face width must be > 0.");
            if (outerRimThick <= 0.0) r.Error("Outer rim thickness must be > 0.");
            else if (m > 0.0 && outerRimThick < 1.5 * m) r.Warn("Thin ring rim warning: outer thickness < 1.5*m.");
            if (pair)
            {
                if (zPinion < 6) r.Error("Pinion tooth count (Z2) must be an integer >= 6.");
                else if (zRing <= zPinion) r.Error("Internal ring teeth (Z) must be greater than pinion teeth (Z2).");
                else if (zRing - zPinion < 8) r.Warn("Tip interference risk: tooth difference (Z - Z2 = " + (zRing - zPinion) + ") is < 8.");
                if (zPinion >= 6 && alphaDeg >= 10.0 && alphaDeg <= 30.0 && zPinion < MinTeethWithoutUndercut(alphaDeg))
                    r.Warn("Pinion undercut risk: Z2 (" + zPinion + ") < minimum (" + MinTeethWithoutUndercut(alphaDeg).ToString("0.#") + ").");
            }
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateRack(double m, double nTeeth, double faceWidth, bool pair, int zPinion)
        {
            MeowFoundations.ValidationResult r = new MeowFoundations.ValidationResult();
            if (m <= 0.0) r.Error("Module (m) must be > 0.");
            else if (!IsIso54Module(m)) r.Warn("Module " + m + " is not an ISO 54 Series I preferred value.");
            if (nTeeth < 2.0) r.Error("Number of rack teeth (N) must be >= 2.");
            if (faceWidth <= 0.0) r.Error("Rack thickness must be > 0.");
            if (pair)
            {
                if (zPinion < 6) r.Error("Pinion tooth count (Z1) must be an integer >= 6.");
                else if (zPinion < MinTeethWithoutUndercut(20.0)) r.Warn("Pinion undercut risk at 20 deg: Z1 (" + zPinion + ") < 17.");
            }
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateWorm(double m, double wormDia, double wormTurns, int wormStarts, int wheelZ, double wheelThick)
        {
            MeowFoundations.ValidationResult r = new MeowFoundations.ValidationResult();
            if (m <= 0.0) r.Error("Module (m) must be > 0.");
            else if (!IsIso54Module(m)) r.Warn("Module " + m + " is not an ISO 54 Series I preferred value.");
            if (wormDia <= 0.0) r.Error("Worm pitch diameter (D) must be > 0.");
            else if (m > 0.0 && wormDia <= 2.5 * m) r.Error("Worm pitch diameter (D) must be > 2.5*m to clear root radius.");
            else if (m > 0.0 && wormDia < 6.0 * m) r.Warn("Worm pitch diameter D < 6*m is unusually slender.");
            if (wormTurns < 1.0) r.Error("Worm thread turns (N) must be >= 1.");
            if (wormStarts < 1) r.Error("Number of worm starts (NW) must be an integer >= 1.");
            if (wheelZ < 6) r.Error("Wheel tooth count (Z) must be an integer >= 6.");
            if (wheelThick <= 0.0) r.Error("Wheel thickness must be > 0.");
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateBoltNut(
            double boltDia, double pitch, double angleDeg, double headHeight, double boltLength,
            double threadLength, double nutDia, double nutHeight, string threadType)
        {
            MeowFoundations.ValidationResult r = new MeowFoundations.ValidationResult();
            if (boltDia <= 0.0) r.Error("Bolt nominal diameter must be > 0.");
            if (pitch <= 0.0) r.Error("Pitch must be > 0.");
            else if (boltDia > 0.0 && pitch >= boltDia / 2.0) r.Error("Pitch must be smaller than half the nominal diameter.");
            if (angleDeg <= 0.0 || angleDeg >= 120.0) r.Error("Thread profile angle must be between 0 and 120 deg.");
            else
            {
                double std = ExpectedThreadAngleDeg(threadType);
                if (Math.Abs(angleDeg - std) > 0.1) r.Warn("Custom profile angle " + angleDeg + " deg (standard for " + threadType + " is " + std + " deg).");
            }
            if (headHeight <= 0.0) r.Error("Head height must be > 0.");
            if (boltLength <= 0.0) r.Error("Bolt length must be > 0.");
            if (threadLength < 0.0) r.Error("Thread length cannot be negative.");
            if (threadLength > boltLength && boltLength > 0.0) r.Error("Thread length must be <= bolt length.");
            if (nutDia > 0.0 && boltDia > 0.0 && Math.Abs(nutDia - boltDia) > 1e-4) r.Error("Nut nominal diameter must match bolt diameter.");
            if (nutHeight <= 0.0) r.Error("Nut height must be > 0.");
            return r;
        }

        /// <summary>
        /// Validation matching ModuleThreadTap's actual controls:
        /// boltDia = major diameter d, nutMinorDia = nut hole / minor diameter D1 (<= boltDia),
        /// taperAngleDeg = shank taper angle (0 deg for standard cylindrical bolt).
        /// </summary>
        public static MeowFoundations.ValidationResult ValidateBoltNutModule(
            double boltDia, double pitch, double taperAngleDeg, double boltHeight, double nutMinorDia, double nutHeight)
        {
            MeowFoundations.ValidationResult r = new MeowFoundations.ValidationResult();
            if (boltDia <= 0.0) r.Error("Bolt nominal diameter must be > 0.");
            if (pitch <= 0.0) r.Error("Pitch must be > 0.");
            else if (boltDia > 0.0 && pitch >= boltDia / 2.0) r.Error("Pitch must be smaller than half the bolt nominal diameter.");
            if (taperAngleDeg < 0.0 || taperAngleDeg >= 45.0) r.Error("Taper angle must be between 0 and 45 deg (0 deg for a straight bolt).");
            else if (taperAngleDeg > 15.0) r.Warn("Large shank taper angle (" + taperAngleDeg + " deg) may fail thread sweep.");
            if (boltHeight <= 0.0) r.Error("Bolt height/length must be > 0.");
            else if (pitch > 0.0 && boltHeight < 2.0 * pitch) r.Error("Bolt height must be at least 2 * pitch.");
            if (nutMinorDia <= 0.0) r.Error("Nut inner/minor diameter must be > 0.");
            else if (boltDia > 0.0 && nutMinorDia > boltDia) r.Error("Nut inner/minor diameter (" + nutMinorDia + ") cannot exceed bolt nominal diameter (" + boltDia + ").");
            if (boltDia > 0.0 && nutMinorDia > 0.0 && nutMinorDia <= boltDia && pitch > 0.0 && boltHeight > 0.0 && taperAngleDeg > 0.0 && taperAngleDeg < 45.0)
            {
                double hIso = (Math.Sqrt(3.0) / 2.0) * pitch;
                double threadDepth = (boltDia - nutMinorDia) / 2.0 + hIso / 4.0;
                double tipRadius = (boltDia / 2.0) - boltHeight * Math.Tan(DegToRad(taperAngleDeg));
                if (tipRadius <= threadDepth)
                {
                    r.Error("Tapered bolt tip radius (" + tipRadius.ToString("0.00") + " mm) collapses below thread depth (" + threadDepth.ToString("0.00") + " mm). Reduce taper angle or bolt height.");
                }
            }
            if (nutHeight <= 0.0) r.Error("Nut height must be > 0.");
            else if (boltHeight > 0.0 && nutHeight > boltHeight) r.Warn("Nut height (" + nutHeight + ") exceeds bolt length (" + boltHeight + ").");
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateThreadOnPart(double pitch, double depth)
        {
            MeowFoundations.ValidationResult r = new MeowFoundations.ValidationResult();
            if (pitch <= 0.0) r.Error("Thread pitch must be > 0.");
            if (depth <= 0.0) r.Error("Thread depth/length must be > 0.");
            else if (pitch > 0.0 && depth < pitch) r.Warn("Thread depth (" + depth + ") is smaller than one pitch (" + pitch + ").");
            return r;
        }
    }
}
