using System;
using System.Collections.Generic;
using System.IO;

using UnityEngine;

namespace Cthulhu.Systems
{
	public class FileDataService // TODO Interface here later if needed
	{
		private ISerializer serializer;
		private string dataPath;
		private string fileExtension;

		public FileDataService(ISerializer serializer)
		{
			this.dataPath = Application.persistentDataPath;
			this.fileExtension = "json";
			this.serializer = serializer;
		}

		string GetPathToFile(string fileName)
			=> Path.Combine(this.dataPath, string.Concat(fileName, ".", this.fileExtension));

		public void Save(string name, SaveData data, bool overwrite = true)
		{
			var fileLocation = this.GetPathToFile(name);

			if (!overwrite && File.Exists(fileLocation))
				throw new IOException($"The file '{data.Name}.{this.fileExtension}' already exists and cannot be overwritten.");

			data.Name = name;
			File.WriteAllText(fileLocation, this.serializer.Serialize(data));
		}

		public SaveData Load(string name)
		{
			var fileLocation = this.GetPathToFile(name);

			if (!File.Exists(fileLocation))
				throw new ArgumentException($"No SaveData with name '{name}'");

			return this.serializer.Deserialize<SaveData>(File.ReadAllText(fileLocation));
		}

		public void Delete(string name)
		{
			var fileLocation = this.GetPathToFile(name);

			if (File.Exists(fileLocation))
				File.Delete(fileLocation);
		}

		public void DeleteAll()
		{
			foreach (var filePath in Directory.GetFiles(this.dataPath))
				File.Delete(filePath);
		}

		public IEnumerable<string> ListSaves()
		{
			foreach (var path in Directory.EnumerateFiles(this.dataPath))
			{
				if (Path.GetExtension(path) == this.fileExtension)
					yield return Path.GetFileNameWithoutExtension(path);
			}
		}
	}
}