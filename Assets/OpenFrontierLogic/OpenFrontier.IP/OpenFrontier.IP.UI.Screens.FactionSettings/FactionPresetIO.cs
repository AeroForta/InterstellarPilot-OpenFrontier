using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenFrontier.IP.Engine;
using OpenFrontier.IP.Engine.Factions;
using OpenFrontier.IP.Engine.Fleets.FleetFormations;
using OpenFrontier.IP.Engine.SaveGame;
using OpenFrontier.IP.SavedGames.V2.Model;
using UnityEngine;

namespace OpenFrontier.IP.UI.Screens.FactionSettings
{
	/// <summary>Binary files of faction settings, and moving settings in and out of the running game.</summary>
	public static class FactionPresetIO
	{
		private const string Magic = "OpenFrontierFactionSettings";

		private const int FormatVersion = 1;

		private const int MaxRanks = 10000;

		private static string Folder => Path.Combine(Application.persistentDataPath, "FactionSettings");

		// Outside the folder, so it is not listed as a preset.
		private static string DefaultRanksPath => Path.Combine(Application.persistentDataPath, "DefaultRanks." + SaveGameUtilities.Extension);

		public static List<FactionPreset> LoadAll()
		{
			List<FactionPreset> presets = new List<FactionPreset>();
			if (Directory.Exists(Folder))
			{
				foreach (string path in Directory.GetFiles(Folder, "*." + SaveGameUtilities.Extension))
				{
					if (TryRead(path, out FactionPreset preset))
					{
						presets.Add(preset);
					}
				}
			}
			return presets.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToList();
		}

		/// <summary>Writes back to the preset's own file, or to a new one.</summary>
		public static void Save(FactionPreset preset)
		{
			if (string.IsNullOrEmpty(preset.FilePath))
			{
				Directory.CreateDirectory(Folder);
				string name = string.Join("_", (preset.Name ?? "Faction").Split(Path.GetInvalidFileNameChars()));
				string path = Path.Combine(Folder, name + "." + SaveGameUtilities.Extension);
				for (int i = 2; File.Exists(path); i++)
				{
					path = Path.Combine(Folder, name + " " + i + "." + SaveGameUtilities.Extension);
				}
				preset.FilePath = path;
			}
			Write(preset, preset.FilePath);
		}

		public static FactionPreset LoadDefaultRanks()
		{
			return File.Exists(DefaultRanksPath) && TryRead(DefaultRanksPath, out FactionPreset preset) ? preset : null;
		}

		public static void SaveDefaultRanks(FactionPreset preset)
		{
			Write(preset, DefaultRanksPath);
		}

		private static void Write(FactionPreset preset, string path)
		{
			using (BinaryWriter writer = new BinaryWriter(File.Create(path)))
			{
				writer.Write(Magic);
				writer.Write(FormatVersion);
				writer.Write(preset.Name ?? string.Empty);
				writer.Write(preset.PilotName ?? string.Empty);
				writer.Write(preset.IsMale);
				writer.Write(preset.Title ?? string.Empty);
				writer.Write(preset.FactionName ?? string.Empty);
				writer.Write(preset.FactionShortName ?? string.Empty);
				writer.Write(preset.FormationId);
				writer.Write(preset.TradeIllegalGoods);
				WriteRanks(writer, preset.PilotRanks);
				WriteRanks(writer, preset.StationRanks);
			}
		}

		public static bool TryRead(string path, out FactionPreset preset)
		{
			preset = null;
			try
			{
				using (BinaryReader reader = new BinaryReader(File.OpenRead(path)))
				{
					if (reader.ReadString() != Magic || reader.ReadInt32() > FormatVersion)
					{
						return false;
					}
					preset = new FactionPreset
					{
						FilePath = path,
						Name = reader.ReadString(),
						PilotName = reader.ReadString(),
						IsMale = reader.ReadBoolean(),
						Title = reader.ReadString(),
						FactionName = reader.ReadString(),
						FactionShortName = reader.ReadString(),
						FormationId = reader.ReadInt32(),
						TradeIllegalGoods = reader.ReadBoolean(),
						PilotRanks = ReadRanks(reader),
						StationRanks = ReadRanks(reader)
					};
				}
				return true;
			}
			catch (Exception exception)
			{
				// Some other kind of file, or a damaged one.
				Debug.LogWarning("Not a faction settings file: " + path + " (" + exception.Message + ")");
				preset = null;
				return false;
			}
		}

		private static void WriteRanks(BinaryWriter writer, List<ModelPilotRankLevel> levels)
		{
			writer.Write(levels.Count);
			foreach (ModelPilotRankLevel level in levels)
			{
				writer.Write(level.Name ?? string.Empty);
				writer.Write(level.ShortName ?? string.Empty);
				writer.Write(level.Kills);
				writer.Write(level.Number);
			}
		}

		private static List<ModelPilotRankLevel> ReadRanks(BinaryReader reader)
		{
			int count = reader.ReadInt32();
			if (count < 0 || count > MaxRanks)
			{
				throw new InvalidDataException("Bad rank count");
			}
			List<ModelPilotRankLevel> levels = new List<ModelPilotRankLevel>();
			for (int i = 0; i < count; i++)
			{
				levels.Add(new ModelPilotRankLevel { Name = reader.ReadString(), ShortName = reader.ReadString(), Kills = reader.ReadInt32(), Number = reader.ReadInt32() });
			}
			return levels;
		}

		/// <summary>Fills a preset from the current game.</summary>
		public static void Capture(FactionPreset preset, Faction faction)
		{
			Person player = EngineASX.Instance.LocalPlayer.Person;
			preset.PilotName = player.CustomName;
			preset.IsMale = player.IsMale;
			preset.Title = player.CustomTitle;
			preset.FactionName = faction.Name;
			preset.FactionShortName = faction.ShortName;
			preset.FormationId = faction.PreferredFormationStyle != null ? faction.PreferredFormationStyle.UniqueId : -1;
			preset.TradeIllegalGoods = faction.TradeIllegalGoods;
			preset.PilotRanks = PlayerPilotRanks.Copy(PlayerPilotRanks.GetLevels(faction, false));
			preset.StationRanks = PlayerPilotRanks.Copy(PlayerPilotRanks.GetLevels(faction, true));
		}

		public static void Apply(FactionPreset preset, Faction faction)
		{
			Person player = EngineASX.Instance.LocalPlayer.Person;
			if (!string.IsNullOrWhiteSpace(preset.PilotName))
			{
				player.CustomName = preset.PilotName;
				player.RefreshName();
			}
			player.IsMale = preset.IsMale;
			player.CustomTitle = preset.Title;
			if (!string.IsNullOrWhiteSpace(preset.FactionName))
			{
				faction.Name = preset.FactionName;
				faction.ShortName = preset.FactionShortName;
				faction.ClearGeneratedName();
			}
			faction.TradeIllegalGoods = preset.TradeIllegalGoods;
			FleetFormationStyle style = GameController.Instance.GameSettings.FormationSettings.FormationStyles.FirstOrDefault(e => e.UniqueId == preset.FormationId);
			faction.PreferredFormationStyle = style;
			if (style != null && EngineASX.Instance.CachedFleetSettingsController.HasDefaultFleetSettings)
			{
				EngineASX.Instance.CachedFleetSettingsController.DefaultFleetSettings.FormationId = style.UniqueId;
			}
			if (preset.PilotRanks.Count > 0)
			{
				PlayerPilotRanks.ReplaceLadder(faction, false, PlayerPilotRanks.Copy(preset.PilotRanks));
			}
			if (preset.StationRanks.Count > 0)
			{
				PlayerPilotRanks.ReplaceLadder(faction, true, PlayerPilotRanks.Copy(preset.StationRanks));
			}
		}
	}
}
