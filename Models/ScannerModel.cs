/*
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

using Scandit.DataCapture.Barcode.Data;
using Scandit.DataCapture.Barcode.Spark.Capture;
using Scandit.DataCapture.Barcode.Spark.UI;
using Scandit.DataCapture.Core.Capture;

namespace ListBuildingSample.Models
{
    public class ScannerModel
    {
        // Enter your Scandit License key here.
        // Your Scandit License key is available via your Scandit SDK web account.
        public const string SCANDIT_LICENSE_KEY = "__LICENSE_KEY_GOES_HERE__";

        private static readonly Lazy<ScannerModel> instance = new(
            valueFactory: () => new ScannerModel(), LazyThreadSafetyMode.PublicationOnly);

        public static ScannerModel Instance => instance.Value;

        private ScannerModel()
        {
            this.DataCaptureContext = DataCaptureContext.ForLicenseKey(SCANDIT_LICENSE_KEY);

            SparkScanSettings settings = new();

            // The settings instance initially has all types of barcodes (symbologies) disabled.
            // For the purpose of this sample we enable a very generous set of symbologies.
            // In your own app ensure that you only enable the symbologies that your app requires as
            // every additional enabled symbology has an impact on processing times.
            HashSet<Symbology> symbologies = new()
            {
                //Symbology.Ean13Upca,
                //Symbology.Ean8,
                //Symbology.Upce,
                //Symbology.Code39,
                //Symbology.Code128,
                //Symbology.InterleavedTwoOfFive,
                Symbology.DataMatrix,
                Symbology.Qr
            };

            settings.EnableSymbologies(symbologies);

            SparkScanViewSettings viewSettings = new();
            viewSettings.DefaultMiniPreviewSize = SparkScanMiniPreviewSize.Expanded;
            ViewSettings = viewSettings;

            // Some linear/1d barcode symbologies allow you to encode variable-length data.
            // By default, the Scandit Data Capture SDK only scans barcodes in a certain length range.
            // If your application requires scanning of one of these symbologies, and the length is
            // falling outside the default range, you may need to adjust the "active symbol counts"
            // for this symbology. This is shown in the following few lines of code for one of the
            // variable-length symbologies.
            //settings.GetSymbologySettings(Symbology.Code39).ActiveSymbolCounts =
            //    new short[] { 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };

            // Create new spark scan mode with the settings from above.
            this.SparkScan = new SparkScan(settings);
        }

        #region DataCaptureContext
        public DataCaptureContext DataCaptureContext { get; private set; }
        #endregion

        #region SparkScan
        public SparkScan SparkScan { get; private set; }
        #endregion

        public SparkScanViewSettings ViewSettings { get; private set; }
    }
}

public static class SparkScanDiagnostics
{
    public static void LogObjectProperties(object obj, string prefix = "")
    {
        if (obj == null) return;

        var type = obj.GetType();
        var props = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        foreach (var prop in props)
        {
            try
            {
                var value = prop.GetValue(obj);

                if (value == null)
                {
                    Console.WriteLine($"{prefix}{prop.Name}: null");
                    continue;
                }

                // Numeric values
                if (value is float || value is int || value is double)
                {
                    Console.WriteLine($"{prefix}{prop.Name}: {value}");
                }
                // Range-like objects
                else if (value.GetType().Name.Contains("Range"))
                {
                    var minProp = value.GetType().GetProperty("Minimum");
                    var maxProp = value.GetType().GetProperty("Maximum");
                    var min = minProp?.GetValue(value);
                    var max = maxProp?.GetValue(value);
                    Console.WriteLine($"{prefix}{prop.Name}: Min={min}, Max={max}");

                    if (min != null && max != null && (float)max < (float)min)
                    {
                        Console.WriteLine($"⚠️ INVALID RANGE DETECTED in {prefix}{prop.Name}: Min={min}, Max={max}");
                    }
                }
                // Complex object → recurse
                else if (!value.GetType().IsPrimitive && !(value is string) && !(value is TimeSpan))
                {
                    Console.WriteLine($"{prefix}{prop.Name}: {value.GetType().Name}");
                    LogObjectProperties(value, prefix + prop.Name + ".");
                }
                else
                {
                    Console.WriteLine($"{prefix}{prop.Name}: {value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{prefix}{prop.Name}: Error reading property - {ex.Message}");
            }
        }
    }
}