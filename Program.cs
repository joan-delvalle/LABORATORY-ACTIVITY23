using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY23
{
    internal class Program
    {
        class FileName
        {
            public string Original { get; set; }
            public string BaseName { get; set; }
            public int Version { get; set; }

            private static Regex versionPattern = new Regex(
                @"^(.*?)(?:\(v(\d+)\))?$",
                RegexOptions.IgnoreCase
            );

            public FileName(string name)
            {
                Original = name.Trim();

                Match match = versionPattern.Match(Original);
                BaseName = match.Groups[1].Value.Trim();
                Version = match.Groups[2].Success ? int.Parse(match.Groups[2].Value) : 0;
            }

            public string GetFullName()
            {
                return Version > 0 ? $"{BaseName}(v{Version})" : BaseName;
            }
        }

        static void Main(string[] args)
        {
            List<string> existingNames = new List<string>
            {
                "Report", "Report(v1)", "Summary", "Data", "Data(v2)"
            };

            List<string> newNames = new List<string>
            {
                "Report", "Summary", "Data", "Notes", "Report"
            };

            Console.WriteLine(" Existing Files ");
            foreach (var name in existingNames)
                Console.WriteLine(name);

            Console.WriteLine("\n New Files to Add ");
            foreach (var name in newNames)
                Console.WriteLine(name);

            List<string> finalNames = new List<string>(existingNames);
            foreach (string incoming in newNames)
            {
                string uniqueName = GetUniqueName(finalNames, incoming);
                finalNames.Add(uniqueName);
            }

            Console.WriteLine("\n Final File List ");
            foreach (var name in finalNames)
                Console.WriteLine(name);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static string GetUniqueName(List<string> currentList, string incomingName)
        {
            FileName file = new FileName(incomingName);
            int version = file.Version;

            HashSet<string> lowerNames = new HashSet<string>(
                currentList.Select(n => n.ToLower())
            );

            string candidate = file.GetFullName();
            while (lowerNames.Contains(candidate.ToLower()))
            {
                version++;
                file.Version = version;
                candidate = file.GetFullName();
            }

            return candidate;
        }
    }
}


