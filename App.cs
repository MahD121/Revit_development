using Autodesk.Revit.UI;
using System;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;
using System.Windows;

namespace BIM2Print
{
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

            // Create Ribbon Tab here
            application.CreateRibbonTab("Printify");

            // Creating the buttons here
            string path = Assembly.GetExecutingAssembly().Location;

            PushButtonData button1 = new PushButtonData("Location Line", "Location Line", path, "BIM2Print.LocationLine")
            {
                ToolTip = "Adjust the location line of the selected Wall."
            };
            PushButtonData button2 = new PushButtonData("All", "All", path, "BIM2Print.ClickToThickAll")
            {
                ToolTip = "Change the thickness of several elements all at once."
            };
            PushButtonData button3 = new PushButtonData("Wall", "Wall", path, "BIM2Print.ClickToThickWall")
            {
                ToolTip = "Resize the selected Wall."
            };
            PushButtonData button4 = new PushButtonData("Floor Slab", "Floor Slab", path, "BIM2Print.ClickToThickFloor")
            {
                ToolTip = "Resize the selected Floor Slab."
            };
            PushButtonData button5 = new PushButtonData("Roof", "Roof", path, "BIM2Print.ClickToThickRoof")
            {
                ToolTip = "Resize the selected roof."
            };
            PushButtonData button6 = new PushButtonData("Column", "Column", path, "BIM2Print.ClickToThickColumn")
            {
                ToolTip = "Resize the selected column type."
            };
            PushButtonData button7 = new PushButtonData("Foundation Slab", "Foundation Slab", path, "BIM2Print.ClickToThickFoundationSlab")
            {
                ToolTip = "Resize the selected foundation slab."
            };
            PushButtonData button8 = new PushButtonData("Help", "Help", path, "BIM2Print.HelpButton")
            {
                ToolTip = "Direct access to the Tutorial and Support."
            };

            // Add more button data as needed


            // Create the panel here
            RibbonPanel panel = application.CreateRibbonPanel("Printify", "S" +
                "caling Revit elements for 3D Printing");

            // Load images from resources here
            System.Resources.ResourceManager rm = Properties.Resources.ResourceManager;
            System.Drawing.Bitmap bitmap1 = (System.Drawing.Bitmap)rm.GetObject("LocationLine");
            System.Drawing.Bitmap bitmap2 = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_All");
            System.Drawing.Bitmap bitmap3 = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Wall");
            System.Drawing.Bitmap bitmap4 = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Floor");
            System.Drawing.Bitmap bitmap5 = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Roof");
            System.Drawing.Bitmap bitmap6 = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Column");
            System.Drawing.Bitmap bitmap7 = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_ClicktoThick_Foundation_Slab");
            System.Drawing.Bitmap bitmap8 = (System.Drawing.Bitmap)rm.GetObject("BIM2Print_Icons_32x32_HelpButton");

            // Add more bitmaps as needed


            // Convert System.Drawing.Bitmap to BitmapImage
            BitmapImage LocationLine, BIM2Print_Icons_32x32_ClicktoThick_All, BIM2Print_Icons_32x32_ClicktoThick_Wall, BIM2Print_Icons_32x32_ClicktoThick_Floor, BIM2Print_Icons_32x32_ClicktoThick_Roof, BIM2Print_Icons_32x32_ClicktoThick_Column, BIM2Print_Icons_32x32_ClicktoThick_Foundation_Slab, BIM2Print_Icons_32x32_HelpButton;

            LocationLine = ConvertBitmapToBitmapImage(bitmap1);
            BIM2Print_Icons_32x32_ClicktoThick_All = ConvertBitmapToBitmapImage(bitmap2);
            BIM2Print_Icons_32x32_ClicktoThick_Wall = ConvertBitmapToBitmapImage(bitmap3);
            BIM2Print_Icons_32x32_ClicktoThick_Floor = ConvertBitmapToBitmapImage(bitmap4);
            BIM2Print_Icons_32x32_ClicktoThick_Roof = ConvertBitmapToBitmapImage(bitmap5);
            BIM2Print_Icons_32x32_ClicktoThick_Column = ConvertBitmapToBitmapImage(bitmap6);
            BIM2Print_Icons_32x32_ClicktoThick_Foundation_Slab = ConvertBitmapToBitmapImage(bitmap7);
            BIM2Print_Icons_32x32_HelpButton = ConvertBitmapToBitmapImage(bitmap8);

            // Now you can use these BitmapImage instances for your buttons
            PushButton pushButton1 = panel.AddItem(button1) as PushButton;
            PushButton pushButton2 = panel.AddItem(button2) as PushButton;
            PushButton pushButton3 = panel.AddItem(button3) as PushButton;
            PushButton pushButton4 = panel.AddItem(button4) as PushButton;
            PushButton pushButton5 = panel.AddItem(button5) as PushButton;
            PushButton pushButton6 = panel.AddItem(button6) as PushButton;
            PushButton pushButton7 = panel.AddItem(button7) as PushButton;
            PushButton pushButton8 = panel.AddItem(button8) as PushButton;

            // Add more buttons as needed

            pushButton1.LargeImage = LocationLine;
            pushButton2.LargeImage = BIM2Print_Icons_32x32_ClicktoThick_All;
            pushButton3.LargeImage = BIM2Print_Icons_32x32_ClicktoThick_Wall;
            pushButton4.LargeImage = BIM2Print_Icons_32x32_ClicktoThick_Floor;
            pushButton5.LargeImage = BIM2Print_Icons_32x32_ClicktoThick_Roof;
            pushButton6.LargeImage = BIM2Print_Icons_32x32_ClicktoThick_Column;
            pushButton7.LargeImage = BIM2Print_Icons_32x32_ClicktoThick_Foundation_Slab;
            pushButton8.LargeImage = BIM2Print_Icons_32x32_HelpButton;



            // Set images for more buttons as needed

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
