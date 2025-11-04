using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing; 

class Program
{
    static void Main()
    {
        string inputDir = @"C:\Users\Yashraj.Chavan\source\repos\ThumbnailParallel\ThumbnailParallel\Images\Input";
        string outputDir = @"C:\Users\Yashraj.Chavan\source\repos\ThumbnailParallel\ThumbnailParallel\Images\Output";

        if (!Directory.Exists(inputDir))
        {
            Console.WriteLine("❌ Input folder not found!");
            return;
        }

        
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        string[] imageFiles = Directory.GetFiles(inputDir, "*.*", SearchOption.TopDirectoryOnly);

        if (imageFiles.Length == 0)
        {
            Console.WriteLine("⚠️ No images found in input folder!");
            return;
        }

        Console.WriteLine($"Found {imageFiles.Length} images. Processing in parallel...\n");

        int total = imageFiles.Length;
        int processedCount = 0;

        
        Parallel.ForEach(imageFiles, (imagePath) =>
        {
            try
            {
                string fileName = Path.GetFileName(imagePath);
                string outputPath = Path.Combine(outputDir, fileName);

                using (Image image = Image.Load(imagePath))
                {
                 
                    image.Mutate(x => x.Resize(150, 150));

                   
                    image.Save(outputPath);
                }

                int current = Interlocked.Increment(ref processedCount);
                Console.WriteLine($"✅ [{current}/{total}] Processed: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error processing {imagePath}: {ex.Message}");
            }
        });

        Console.WriteLine("\n🎉 All images resized successfully!");
        Console.ReadLine();
    }
}
