using System.Collections.Generic;

namespace ReBIM121
{
    /// <summary>
    /// Represents a 3D printer profile with recommended settings for
    /// exporting architectural Revit models to STL for 3D printing.
    /// Re-BIM 121 | Printables — Mohammad Mahdi Jafari
    /// </summary>
    public class PrinterProfile
    {
        // ── Identity ────────────────────────────────────────────────────────────
        public string Name { get; set; }
        public string Category { get; set; }      // "FDM Budget" | "FDM Prosumer" | "FDM Professional" | "Resin"

        // ── Hardware specs ───────────────────────────────────────────────────────
        public double NozzleDiameterMm { get; set; }
        public double BuildX { get; set; }          // mm
        public double BuildY { get; set; }          // mm
        public double BuildZ { get; set; }          // mm
        public double LayerHeightMm { get; set; }   // recommended layer height

        // ── STL export settings ─────────────────────────────────────────────────
        public string RecommendedResolution { get; set; }   // "Coarse" | "Medium" | "Fine"
        public string ExportFormat { get; set; }            // "Binary" | "ASCII"
        public string Units { get; set; }                   // always "Millimeters" for 3D printing
        public int RecommendedScaleDenominator { get; set; } // e.g. 100 → 1:100

        // ── Min recommended element dimensions (cm) ─────────────────────────────
        public double MinWallThicknessCm { get; set; }
        public double MinFloorThicknessCm { get; set; }
        public double MinRoofThicknessCm { get; set; }
        public double MinColumnDiameterCm { get; set; }
        public double MinFoundationSlabThicknessCm { get; set; }

        // ── Info ─────────────────────────────────────────────────────────────────
        public string Notes { get; set; }

        // ── Helpers ──────────────────────────────────────────────────────────────
        public string BuildVolumeDisplay =>
            $"{BuildX:0}×{BuildY:0}×{BuildZ:0} mm";

        public string InfoSummary =>
            $"Build: {BuildVolumeDisplay}  |  " +
            (NozzleDiameterMm > 0
                ? $"Nozzle: {NozzleDiameterMm:0.0##} mm  |  "
                : $"XY Res: {NozzleDiameterMm * 1000:0.0} µm  |  ") +
            $"Layer: {LayerHeightMm:0.0##} mm  |  Scale: 1:{RecommendedScaleDenominator}";

        public string MinThicknessDisplay =>
            $"Wall: {MinWallThicknessCm * 10:0.0} mm  " +
            $"Floor: {MinFloorThicknessCm * 10:0.0} mm  " +
            $"Roof: {MinRoofThicknessCm * 10:0.0} mm  " +
            $"Column Ø: {MinColumnDiameterCm * 10:0.0} mm  " +
            $"Foundation: {MinFoundationSlabThicknessCm * 10:0.0} mm";

        // ────────────────────────────────────────────────────────────────────────
        // Built-in profiles — top 10 printers, values from manufacturer specs
        // and community best-practice for architectural model printing.
        // ────────────────────────────────────────────────────────────────────────
        public static List<PrinterProfile> GetAllProfiles()
        {
            return new List<PrinterProfile>
            {
                // ── Placeholder "Select a printer…" entry ──────────────────────
                new PrinterProfile
                {
                    Name                        = "— Select a printer —",
                    Category                    = "",
                    NozzleDiameterMm            = 0,
                    BuildX = 0, BuildY = 0, BuildZ = 0,
                    LayerHeightMm               = 0,
                    RecommendedResolution       = "Medium",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 100,
                    MinWallThicknessCm          = 0.20,
                    MinFloorThicknessCm         = 0.20,
                    MinRoofThicknessCm          = 0.16,
                    MinColumnDiameterCm         = 0.20,
                    MinFoundationSlabThicknessCm= 0.24,
                    Notes                       = ""
                },

                // 1 ── Prusa MK4 ────────────────────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "Prusa MK4",
                    Category                    = "FDM Prosumer",
                    NozzleDiameterMm            = 0.4,
                    BuildX = 250, BuildY = 210, BuildZ = 220,
                    LayerHeightMm               = 0.15,
                    RecommendedResolution       = "Medium",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 100,
                    MinWallThicknessCm          = 0.20,
                    MinFloorThicknessCm         = 0.20,
                    MinRoofThicknessCm          = 0.16,
                    MinColumnDiameterCm         = 0.20,
                    MinFoundationSlabThicknessCm= 0.24,
                    Notes = "Reliable prosumer FDM. Medium resolution gives great architectural prints. " +
                            "250×210mm bed fits most 1:100 building footprints."
                },

                // 2 ── Prusa XL ─────────────────────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "Prusa XL",
                    Category                    = "FDM Prosumer",
                    NozzleDiameterMm            = 0.4,
                    BuildX = 360, BuildY = 360, BuildZ = 360,
                    LayerHeightMm               = 0.15,
                    RecommendedResolution       = "Medium",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 100,
                    MinWallThicknessCm          = 0.20,
                    MinFloorThicknessCm         = 0.20,
                    MinRoofThicknessCm          = 0.16,
                    MinColumnDiameterCm         = 0.20,
                    MinFoundationSlabThicknessCm= 0.24,
                    Notes = "Largest Prusa build volume (360mm). Ideal for full-building 1:100 models. " +
                            "Multi-tool head support for multi-material prints."
                },

                // 3 ── BambuLab X1C ─────────────────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "BambuLab X1C",
                    Category                    = "FDM Prosumer",
                    NozzleDiameterMm            = 0.4,
                    BuildX = 256, BuildY = 256, BuildZ = 256,
                    LayerHeightMm               = 0.15,
                    RecommendedResolution       = "Fine",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 100,
                    MinWallThicknessCm          = 0.20,
                    MinFloorThicknessCm         = 0.20,
                    MinRoofThicknessCm          = 0.16,
                    MinColumnDiameterCm         = 0.20,
                    MinFoundationSlabThicknessCm= 0.24,
                    Notes = "High-speed CoreXY. Fine resolution is recommended — the X1C handles large " +
                            "triangle counts well in Bambu Studio. AMS supports multi-color element output."
                },

                // 4 ── BambuLab P1S ─────────────────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "BambuLab P1S",
                    Category                    = "FDM Prosumer",
                    NozzleDiameterMm            = 0.4,
                    BuildX = 256, BuildY = 256, BuildZ = 256,
                    LayerHeightMm               = 0.20,
                    RecommendedResolution       = "Fine",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 100,
                    MinWallThicknessCm          = 0.20,
                    MinFloorThicknessCm         = 0.20,
                    MinRoofThicknessCm          = 0.16,
                    MinColumnDiameterCm         = 0.20,
                    MinFoundationSlabThicknessCm= 0.24,
                    Notes = "Fully enclosed CoreXY. Excellent for ABS/ASA engineering materials. " +
                            "Fine STL tessellation makes the most of its precision."
                },

                // 5 ── BambuLab A1 Mini ─────────────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "BambuLab A1 Mini",
                    Category                    = "FDM Budget",
                    NozzleDiameterMm            = 0.4,
                    BuildX = 180, BuildY = 180, BuildZ = 180,
                    LayerHeightMm               = 0.20,
                    RecommendedResolution       = "Medium",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 200,
                    MinWallThicknessCm          = 0.20,
                    MinFloorThicknessCm         = 0.20,
                    MinRoofThicknessCm          = 0.16,
                    MinColumnDiameterCm         = 0.20,
                    MinFoundationSlabThicknessCm= 0.24,
                    Notes = "Compact 180mm bed — use 1:200 scale for most buildings. " +
                            "At 1:200 a 400mm real column = 2mm printed (right at minimum)."
                },

                // 6 ── Creality Ender 3 V3 ─────────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "Creality Ender 3 V3",
                    Category                    = "FDM Budget",
                    NozzleDiameterMm            = 0.4,
                    BuildX = 220, BuildY = 220, BuildZ = 250,
                    LayerHeightMm               = 0.20,
                    RecommendedResolution       = "Medium",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 100,
                    MinWallThicknessCm          = 0.24,
                    MinFloorThicknessCm         = 0.24,
                    MinRoofThicknessCm          = 0.20,
                    MinColumnDiameterCm         = 0.30,
                    MinFoundationSlabThicknessCm= 0.30,
                    Notes = "Popular entry-level FDM. Conservative minimums recommended for reliable prints. " +
                            "Thicker elements reduce print failures on this machine."
                },

                // 7 ── Creality K1 Max ──────────────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "Creality K1 Max",
                    Category                    = "FDM Mid-Range",
                    NozzleDiameterMm            = 0.4,
                    BuildX = 300, BuildY = 300, BuildZ = 300,
                    LayerHeightMm               = 0.15,
                    RecommendedResolution       = "Medium",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 100,
                    MinWallThicknessCm          = 0.20,
                    MinFloorThicknessCm         = 0.20,
                    MinRoofThicknessCm          = 0.16,
                    MinColumnDiameterCm         = 0.20,
                    MinFoundationSlabThicknessCm= 0.24,
                    Notes = "300mm bed is ideal for architectural models at 1:100. " +
                            "High-speed CoreXY; a 30m building fits perfectly on bed at 1:100."
                },

                // 8 ── Ultimaker S5 ─────────────────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "Ultimaker S5",
                    Category                    = "FDM Professional",
                    NozzleDiameterMm            = 0.4,
                    BuildX = 330, BuildY = 240, BuildZ = 300,
                    LayerHeightMm               = 0.10,
                    RecommendedResolution       = "Fine",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 100,
                    MinWallThicknessCm          = 0.15,
                    MinFloorThicknessCm         = 0.16,
                    MinRoofThicknessCm          = 0.12,
                    MinColumnDiameterCm         = 0.15,
                    MinFoundationSlabThicknessCm= 0.20,
                    Notes = "Professional office standard. Fine tessellation + 0.10mm layers deliver " +
                            "highest architectural detail. 0.25mm nozzle option unlocks sub-mm features."
                },

                // 9 ── Formlabs Form 3 (Resin) ──────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "Formlabs Form 3 (Resin)",
                    Category                    = "Resin (MSLA)",
                    NozzleDiameterMm            = 0.085,   // XY laser spot size in mm
                    BuildX = 145, BuildY = 145, BuildZ = 185,
                    LayerHeightMm               = 0.05,
                    RecommendedResolution       = "Fine",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 200,
                    MinWallThicknessCm          = 0.06,
                    MinFloorThicknessCm         = 0.08,
                    MinRoofThicknessCm          = 0.06,
                    MinColumnDiameterCm         = 0.08,
                    MinFoundationSlabThicknessCm= 0.15,
                    Notes = "RESIN TECHNOLOGY — Fine resolution always. 145mm build volume → use 1:200 " +
                            "or 1:500 scale. Models require hollowing + drainage holes. IPA wash + UV cure required."
                },

                // 10 ── Anycubic Kobra 2 Pro ────────────────────────────────────
                new PrinterProfile
                {
                    Name                        = "Anycubic Kobra 2 Pro",
                    Category                    = "FDM Budget",
                    NozzleDiameterMm            = 0.4,
                    BuildX = 220, BuildY = 220, BuildZ = 250,
                    LayerHeightMm               = 0.20,
                    RecommendedResolution       = "Medium",
                    ExportFormat                = "Binary",
                    Units                       = "Millimeters",
                    RecommendedScaleDenominator = 100,
                    MinWallThicknessCm          = 0.20,
                    MinFloorThicknessCm         = 0.20,
                    MinRoofThicknessCm          = 0.16,
                    MinColumnDiameterCm         = 0.20,
                    MinFoundationSlabThicknessCm= 0.24,
                    Notes = "High-speed budget FDM. Similar capability to Ender 3 V3 but faster. " +
                            "220mm bed; use conservative minimums for best reliability."
                },
            };
        }
    }
}
