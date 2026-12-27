using SPCATIAV4.My;

namespace SPCATIAV4
{
    /// <summary>
    /// Form-level validators for Gear and Thread/Tap modules (Phases 3 &amp; 4).
    /// Reads SPF1 controls using MeowFoundations strict parsing and delegates rules to MechanicalMath.
    /// </summary>
    internal static class MeowValidation
    {
        private static bool ParseDouble(MeowFoundations.ValidationResult r, string label, string raw, out double val)
        {
            if (!MeowFoundations.TryParseNumber(raw, out val))
            {
                r.Error(label + " must be a valid number (got '" + (raw ?? "").Trim() + "').");
                return false;
            }
            return true;
        }

        private static bool ParseInt(MeowFoundations.ValidationResult r, string label, string raw, out int val)
        {
            if (!MeowFoundations.TryParseInt(raw, out val))
            {
                r.Error(label + " must be a valid integer (got '" + (raw ?? "").Trim() + "').");
                return false;
            }
            return true;
        }

        private static void Merge(MeowFoundations.ValidationResult dst, MeowFoundations.ValidationResult src)
        {
            if (src == null) return;
            dst.Errors.AddRange(src.Errors);
            dst.Warnings.AddRange(src.Warnings);
        }

        public static MeowFoundations.ValidationResult ValidateSpur(bool pair)
        {
            var f = MyProject.Forms.SPF1;
            var r = new MeowFoundations.ValidationResult();
            double m, a, thick, bore; int z1, z2 = 0;
            bool ok = ParseDouble(r, "Module (m)", f.moduleSpureTextBox.Text, out m)
                    & ParseInt(r, "Teeth (Z)", f.ZSpureTextBox.Text, out z1)
                    & ParseDouble(r, "Pressure angle (a)", f.aSpureTextBox.Text, out a)
                    & ParseDouble(r, "Thickness", f.thickSpureTextBox.Text, out thick)
                    & ParseDouble(r, "Bore diameter", f.borediameterSpureTextBox.Text, out bore);
            if (pair) ok &= ParseInt(r, "Teeth (Z2)", f.TextBoxZ2SpureGear.Text, out z2);
            if (ok)
            {
                Merge(r, pair
                    ? MechanicalMath.ValidateGearPair(m, z1, z2, a, 0.0, thick, bore)
                    : MechanicalMath.ValidateGear(m, z1, a, 0.0, thick, bore));
            }
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateHelical(bool pair)
        {
            var f = MyProject.Forms.SPF1;
            var r = new MeowFoundations.ValidationResult();
            double m, a, beta, thick, bore; int z1, z2 = 0;
            bool ok = ParseDouble(r, "Module (m)", f.TextBoxHelicalModule.Text, out m)
                    & ParseInt(r, "Teeth (Z)", f.TextBoxHelicalZ.Text, out z1)
                    & ParseDouble(r, "Pressure angle", f.TextBoxHelicalPressureAngle.Text, out a)
                    & ParseDouble(r, "Helix angle", f.psiHelicalTextBox.Text, out beta)
                    & ParseDouble(r, "Thickness", f.TextBoxHelicalTick.Text, out thick)
                    & ParseDouble(r, "Bore diameter", f.TextBoxHelicalBoreDia.Text, out bore);
            if (pair) ok &= ParseInt(r, "Teeth (Z2)", f.TextBoxHelicalGearZ2.Text, out z2);
            if (ok)
            {
                Merge(r, pair
                    ? MechanicalMath.ValidateGearPair(m, z1, z2, a, beta, thick, bore)
                    : MechanicalMath.ValidateGear(m, z1, a, beta, thick, bore));
            }
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateInternal(bool pair)
        {
            var f = MyProject.Forms.SPF1;
            var r = new MeowFoundations.ValidationResult();
            double m, a, thick, outerRim; int zRing, zPinion = 0;
            bool ok = ParseDouble(r, "Module (m)", f.TextBoxInternalm.Text, out m)
                    & ParseInt(r, "Internal teeth (Z)", f.TextBoxInternalZ.Text, out zRing)
                    & ParseDouble(r, "Pressure angle (a)", f.aSpureTextBox.Text, out a)
                    & ParseDouble(r, "Thickness", f.TextBoxInternalThick.Text, out thick)
                    & ParseDouble(r, "Outer rim thickness", f.outerInternalTextBox.Text, out outerRim);
            if (pair) ok &= ParseInt(r, "Pinion teeth (Z2)", f.TextBoxInternalGearPairZ2.Text, out zPinion);
            if (ok) Merge(r, MechanicalMath.ValidateInternalGear(m, zRing, a, thick, outerRim, pair, zPinion));
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateBevel(bool pair)
        {
            var f = MyProject.Forms.SPF1;
            var r = new MeowFoundations.ValidationResult();
            double m, a, faceWidth, bore; int z1, z2;
            bool ok = ParseDouble(r, "Module (m)", f.TextBoxBevelm.Text, out m)
                    & ParseInt(r, "Driver teeth (Z1)", f.Z1BevelTextBox.Text, out z1)
                    & ParseInt(r, "Driven teeth (Z2)", f.Z2BevelTextBox.Text, out z2)
                    & ParseDouble(r, "Pressure angle", f.TextBoxBevelPressureAngle.Text, out a)
                    & ParseDouble(r, "Face width", f.idTextBox.Text, out faceWidth)
                    & ParseDouble(r, "Bore diameter", f.TextBoxBevelBoreDia.Text, out bore);
            if (ok)
            {
                Merge(r, pair
                    ? MechanicalMath.ValidateGearPair(m, z1, z2, a, 0.0, faceWidth, bore, true, 90.0, false)
                    : MechanicalMath.ValidateGear(m, z1, a, 0.0, faceWidth, bore, true, z2, 90.0, false));
            }
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateSpiralBevel(bool pair)
        {
            var f = MyProject.Forms.SPF1;
            var r = new MeowFoundations.ValidationResult();
            double m, a, beta, faceWidth; int z1, z2;
            bool ok = ParseDouble(r, "Module (m)", f.TextBoxSpiralBevelm.Text, out m)
                    & ParseInt(r, "Teeth (Z1)", f.TextBoxBoxSpiralBevelZ1.Text, out z1)
                    & ParseInt(r, "Teeth (Z2)", f.TextBoxBoxSpiralBevelZ2.Text, out z2)
                    & ParseDouble(r, "Pressure angle", f.TextBoxSpiralBevelPA.Text, out a)
                    & ParseDouble(r, "Spiral/helix angle", f.TextBoxHelixAngle.Text, out beta)
                    & ParseDouble(r, "Face width (length of teeth)", f.TextBoxSpiralBevelLT.Text, out faceWidth);
            if (ok)
            {
                Merge(r, pair
                    ? MechanicalMath.ValidateGearPair(m, z1, z2, a, beta, faceWidth, 0.0, true, 90.0, true)
                    : MechanicalMath.ValidateGear(m, z1, a, beta, faceWidth, 0.0, true, z2, 90.0, true));
            }
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateRack(bool pair)
        {
            var f = MyProject.Forms.SPF1;
            var r = new MeowFoundations.ValidationResult();
            double m, n, thick; int z1 = 0;
            bool ok = ParseDouble(r, "Module (m)", f.TextBoxRackm.Text, out m)
                    & ParseDouble(r, "Number of teeth (N)", f.TextBoxRackN.Text, out n)
                    & ParseDouble(r, "Thickness", f.TextBoxRackThick.Text, out thick);
            if (pair) ok &= ParseInt(r, "Pinion teeth (Z1)", f.TextBoxRackZ1.Text, out z1);
            if (ok) Merge(r, MechanicalMath.ValidateRack(m, n, thick, pair, z1));
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateWorm()
        {
            var f = MyProject.Forms.SPF1;
            var r = new MeowFoundations.ValidationResult();
            double m, wormD, wormN, wheelThick; int wormNW, wheelZ;
            bool ok = ParseDouble(r, "Module (m)", f.TextBoxWormm.Text, out m)
                    & ParseDouble(r, "Worm diameter (D)", f.TextBoxWormD.Text, out wormD)
                    & ParseDouble(r, "Worm turns (N)", f.TextBoxWormN.Text, out wormN)
                    & ParseInt(r, "Worm starts (NW)", f.TextBoxWormNW.Text, out wormNW)
                    & ParseInt(r, "Wheel teeth (Z)", f.TextBoxWheelZ.Text, out wheelZ)
                    & ParseDouble(r, "Wheel thickness", f.TextBoxWheelThick.Text, out wheelThick);
            if (ok) Merge(r, MechanicalMath.ValidateWorm(m, wormD, wormN, wormNW, wheelZ, wheelThick));
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateBoltNut()
        {
            var f = MyProject.Forms.SPF1;
            var r = new MeowFoundations.ValidationResult();
            double boltD, pitch, angle, boltH, nutD, nutH;
            bool ok = ParseDouble(r, "Bolt diameter", f.TextBoxBoltDiameter.Text, out boltD)
                    & ParseDouble(r, "Bolt pitch", f.TextBoxBoltPitch.Text, out pitch)
                    & ParseDouble(r, "Taper angle", f.TextBoxAngle.Text, out angle)
                    & ParseDouble(r, "Bolt height", f.TextBoxBoltHeight.Text, out boltH)
                    & ParseDouble(r, "Nut inner diameter", f.TextBoxNutDiameter.Text, out nutD)
                    & ParseDouble(r, "Nut height", f.TextBoxNutHeight.Text, out nutH);
            if (ok) Merge(r, MechanicalMath.ValidateBoltNutModule(boltD, pitch, angle, boltH, nutD, nutH));
            return r;
        }

        public static MeowFoundations.ValidationResult ValidateThreadOnPart()
        {
            var f = MyProject.Forms.SPF1;
            var r = new MeowFoundations.ValidationResult();
            double pitch, depth;
            bool ok = ParseDouble(r, "Thread pitch", f.TextBoxPitch.Text, out pitch)
                    & ParseDouble(r, "Thread depth", f.TextBoxThreadDepth.Text, out depth);
            if (ok) Merge(r, MechanicalMath.ValidateThreadOnPart(pitch, depth));
            return r;
        }
    }
}
