using System;
using System.Collections.Generic;
using System.Text;

namespace GrowSmart3
{
    internal class PlantPictures
    {

        public static Task ApplyAsync(PictureBox box, UserPlantRow row)
         => ApplyAsync(box, row.PlantTypeId, row.CommonName, row.DisplayName);

        // New Plant browser and the Add Plant form
        public static async Task ApplyAsync(PictureBox box, PlantTypeItem plant)
        {
            box.SizeMode = PictureBoxSizeMode.Zoom;
            box.Image?.Dispose();
            box.Image = PlantImageService.MakeInitialImage(plant.CommonName);

            var img = await PlantImageService.GetImageAsync(plant);
            await SwapAsync(box, img);
        }

        // harvest log tiles (id and name only)
        public static Task ApplyAsync(PictureBox box, int plantTypeId, string name)
            => ApplyAsync(box, plantTypeId, name, name);

        private static async Task ApplyAsync(PictureBox box, int plantTypeId, string searchName, string letterName)
        {
            box.SizeMode = PictureBoxSizeMode.Zoom;
            box.Image?.Dispose();
            box.Image = PlantImageService.MakeInitialImage(letterName);

            if (plantTypeId <= 0) return;

            var img = await PlantImageService.GetImageAsync(plantTypeId, searchName);
            await SwapAsync(box, img);
        }

        private static Task SwapAsync(PictureBox box, Image? img)
        {
            if (img == null) return Task.CompletedTask;
            if (box.IsDisposed) { img.Dispose(); return Task.CompletedTask; }

            var old = box.Image;
            box.Image = img;
            old?.Dispose();
            return Task.CompletedTask;
        }
    }
}
