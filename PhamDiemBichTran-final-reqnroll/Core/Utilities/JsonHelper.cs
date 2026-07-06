using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using NUnit.Framework;

namespace Core.Utilities
{
    public static class JsonHelper
    {
        public static T ReadFromJsonFile<T>(string relativePath)
        {
            string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,relativePath);

            if (!File.Exists(jsonFilePath))
            {
                throw new FileNotFoundException($"Can not find test data: '{jsonFilePath}'");
            }

            var json = File.ReadAllText(jsonFilePath);

            return JsonConvert.DeserializeObject<T>(json)!;
        }

        public static IEnumerable<TestCaseData> GetTestData<T>(string jsonFileName, Func<T, string> setNameFunc)
        {
            var data = ReadFromJsonFile<List<T>>(jsonFileName) ?? new List<T>();

            foreach (var item in data)
            {
                yield return new TestCaseData(item)
                    .SetName(setNameFunc(item));
            }
        }
    }
}