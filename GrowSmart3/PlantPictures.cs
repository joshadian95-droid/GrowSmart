using System;
using System.Collections.Generic;
using System.Text;

namespace GrowSmart3
{
    internal class PlantPictures
    {
        public static async Task ApplyAsync(PictureBox box, PlantTypeItem plant)
        {
            box.SizeMode = PictureBoxSizeMode.Zoom;
            box.Image?.Dispose();
            box.Image = PlantImageService.MakeInitialImage(plant.CommonName);   // letter first

            var img = await PlantImageService.GetImageAsync(plant);
            if (img == null) return;
            if (box.IsDisposed) { img.Dispose(); return; }   // tile was removed while loading

            var old = box.Image;
            box.Image = img;
            old?.Dispose();
        }
        public static async Task ApplyAsync(PictureBox box, UserPlantRow row)
        {
            box.SizeMode = PictureBoxSizeMode.Zoom;
            box.Image?.Dispose();
            box.Image = PlantImageService.MakeInitialImage(row.DisplayName);

            if (row.PlantTypeId <= 0) return;

            var img = await PlantImageService.GetImageAsync(row.PlantTypeId, row.CommonName);
            if (img == null) return;
            if (box.IsDisposed) { img.Dispose(); return; }

            var old = box.Image;
            box.Image = img;
            old?.Dispose();
        }
    }
}
