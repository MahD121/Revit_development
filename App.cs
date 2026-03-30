using Autodesk.Revit.UI;
using System;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;
using System.Windows;

namespace ReBIM121
{
    /// <summary>
    /// Re-BIM 121 | Printables
    /// Revit 2025 Add-In — Mohammad Mahdi Jafari
    /// https://mahdijafari.com
    /// </summary>
    class App : IExternalApplication
    {
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        public Result OnStartup(UIControlledApplication application)
        {
            // Load settings
            Settings settings = Settings.Load();

            // Show popup window if user has not opted out
            if (!settings.DoNotShowPopup)
            {
                PopupWindow popupWindow = new PopupWindow();
                if (popupWindow.ShowDialog() == true && popupWindow.DoNotShowAgain)
                {
                    settings.DoNotShowPopup = true;
                    settings.Save();
                }
            }

            // Create Ribbon Tab
            application.CreateRibbonTab("Printables");

            string path = Assembly.GetExecutingAssembly().Location;

            // ── Button definitions ──────────────────────────────────────────────
            PushButtonData button1 = new PushButtonData("Location Line", "Location\nLine", path, "ReBIM121.LocationLine")
            {
                ToolTip = "Set selected wall location line to Finish Face Exterior for accurate 3D printing alignment."
            };
            PushButtonData button2 = new PushButtonData("All", "All\nElements", path, "ReBIM121.ClickToThickAll")
            {
                ToolTip = "Batch-resize multiple element types (walls, floors, columns, roofs, foundations) for optimal 3D print dimensions."
            };
            PushButtonData button3 = new PushButtonData("Wall", "Wall", path, "ReBIM121.ClickToThickWall")
            {
                ToolTip = "Resize the selected wall to a printable thickness."
            };
            PushButtonData button4 = new PushButtonData("Floor Slab", "Floor\nSlab", path, "ReBIM121.ClickToThickFloor")
            {
                ToolTip = "Resize the selected floor slab to a printable thickness."
            };
            PushButtonData button5 = new PushButtonData("Roof", "Roof", path, "ReBIM121.ClickToThickRoof")
            {
                ToolTip = "Resize the selected roof to a printable thickness."
            };
            PushButtonData button6 = new PushButtonData("Column", "Column", path, "ReBIM121.ClickToThickColumn")
            {
                ToolTip = "Resize the selected column (rectangular or circular) to printable dimensions."
            };
            PushButtonData button7 = new PushButtonData("Foundation Slab", "Foundation\nSlab", path, "ReBIM121.ClickToThickFoundationSlab")
            {
                ToolTip = "Resize the selected foundation slab to a printable thickness."
            };
            PushButtonData button8 = new PushButtonData("Export STL", "Export\nSTL", path, "ReBIM121.ExportToSTL")
            {
                ToolTip = "Export the current view or selected elements to an STL file for 3D printing. " +
                          "Supports printer-specific profiles, print scale, Binary/ASCII format, and resolution settings."
            };
            PushButtonData button9 = new PushButtonData("Help", "Help", path, "ReBIM121.HelpButton")
            {
                ToolTip = "Open Re-BIM 121 Printables documentation and support at mahdijafari.com."
            };

            // ── Create Ribbon Panel ─────────────────────────────────────────────
            RibbonPanel panel = application.CreateRibbonPanel("Printables",
                "Re-BIM 121 | 3D Print Optimizer");

            // ── Load icons from embedded resources ──────────────────────────────
            System.Resources.ResourceManager rm = Properties.Resources.ResourceManager;

            System.Drawing.Bitmap bmp_LocationLine     = (System.Drawing.Bitmap)rm.GetObject("LocationLine");
            System.Drawing.Bitmap bmp_All              = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_All");
            System.Drawing.Bitmap bmp_Wall             = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Wall");
            System.Drawing.Bitmap bmp_Floor            = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Floor");
            System.Drawing.Bitmap bmp_Roof             = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Roof");
            System.Drawing.Bitmap bmp_Column           = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Column");
            System.Drawing.Bitmap bmp_Foundation       = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Foundation_Slab");
            System.Drawing.Bitmap bmp_Help             = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_HelpButton");

            // ── Convert bitmaps ─────────────────────────────────────────────────
            BitmapImage img_LocationLine  = ConvertBitmapToBitmapImage(bmp_LocationLine);
            BitmapImage img_All           = ConvertBitmapToBitmapImage(bmp_All);
            BitmapImage img_Wall          = ConvertBitmapToBitmapImage(bmp_Wall);
            BitmapImage img_Floor         = ConvertBitmapToBitmapImage(bmp_Floor);
            BitmapImage img_Roof          = ConvertBitmapToBitmapImage(bmp_Roof);
            BitmapImage img_Column        = ConvertBitmapToBitmapImage(bmp_Column);
            BitmapImage img_Foundation    = ConvertBitmapToBitmapImage(bmp_Foundation);
            BitmapImage img_Help          = ConvertBitmapToBitmapImage(bmp_Help);

            // ── Add buttons to panel ────────────────────────────────────────────
            PushButton pushButton1 = panel.AddItem(button1) as PushButton;
            PushButton pushButton2 = panel.AddItem(button2) as PushButton;
            PushButton pushButton3 = panel.AddItem(button3) as PushButton;
            PushButton pushButton4 = panel.AddItem(button4) as PushButton;
            PushButton pushButton5 = panel.AddItem(button5) as PushButton;
            PushButton pushButton6 = panel.AddItem(button6) as PushButton;
            PushButton pushButton7 = panel.AddItem(button7) as PushButton;
            PushButton pushButton8 = panel.AddItem(button8) as PushButton;   // Export STL
            PushButton pushButton9 = panel.AddItem(button9) as PushButton;   // Help

            pushButton1.LargeImage = img_LocationLine;
            pushButton2.LargeImage = img_All;
            pushButton3.LargeImage = img_Wall;
            pushButton4.LargeImage = img_Floor;
            pushButton5.LargeImage = img_Roof;
            pushButton6.LargeImage = img_Column;
            pushButton7.LargeImage = img_Foundation;
            pushButton8.LargeImage = img_All;       // reuse All icon; replace with dedicated STL-export icon
            pushButton9.LargeImage = img_Help;

            return Result.Succeeded;
        }

        private BitmapImage ConvertBitmapToBitmapImage(System.Drawing.Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
                memory.Position = 0;
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                return bitmapImage;
            }
        }
    }
}
