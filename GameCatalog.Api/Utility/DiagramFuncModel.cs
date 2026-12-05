using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Interfaces.Repository;
using GameCatalog.Api.Interfaces.Utility;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Utility
{
	public class DiagramFuncModel: IDiagramFuncModel
	{
        private readonly IGet_List_Repository _get_List_Repository;
        private readonly IGet_Count_Repository _get_Count_Repository;
        private readonly IGet_One_Repository _get_One_Repository;

        public DiagramFuncModel(IGet_List_Repository get_List_Repository, IGet_Count_Repository get_Count_Repository, IGet_One_Repository get_One_Repository)
        {
            _get_List_Repository = get_List_Repository;
			_get_Count_Repository = get_Count_Repository;
            _get_One_Repository = get_One_Repository;
        }

        public List<DataPoint> Diagram_Country_and_Publishers()
        {
            List<DataPoint> x = new List<DataPoint>();            
			var countryData = _get_List_Repository.GetCountriesWithPublishersCount(10); 
            foreach (var data in countryData)
                x.Add(new DataPoint(data.Country.Name, data.PublisherCount, 0));            
            return x;
        }

        public List<DataPoint> Diagram_Country_and_Developers()
		{
            List<DataPoint> x = new List<DataPoint>();            
			var countryData = _get_List_Repository.GetCountriesWithDevelopersCount(10); 
            foreach (var data in countryData)
                x.Add(new DataPoint(data.Country.Name, data.DeveloperCount, 0));
            return x;
        }

		public List<DataPoint> Diagram_Grades_and(int player)
		{
			List<DataPoint> x = new List<DataPoint>();			
			var gameData = _get_List_Repository.GetGradeWithGameCountByPlayer(player);
            foreach (var data in gameData)
				x.Add(new DataPoint($"{data.Grade} grade", data.GameCount, 0));	
			return x;
		}

		public List<DataPoint> Diagram_Yaroslav_and_Denys()
		{
            return new List<DataPoint>()
            {
                new DataPoint("Yaroslav", _get_Count_Repository.GetCountGamesForGradeByPlayer(2), 0),
                new DataPoint("Denys", _get_Count_Repository.GetCountGamesForGradeByPlayer(1), 0)
            };
        }

		public List<DataPoint> Diagram_Platforms()
		{
			List<DataPoint> x = new List<DataPoint>();
			var platformData = _get_List_Repository.GetPlatformWithGameCountByPlayer();
			foreach (var dataPointInfo in platformData)
				x.Add(new DataPoint($"{dataPointInfo.PlatformInfo.Device} + {dataPointInfo.PlatformInfo.Emulator} + {dataPointInfo.PlatformInfo.Version}", dataPointInfo.Count, 0));
			return x;
		}

		public List<DataPoint> Diagram_Platforms_Device_Type()
		{
			List<DataPoint> x = new List<DataPoint>();
			var platformData = _get_List_Repository.GetPlatformWithGameCountByPlayerByDeviceType();
			foreach (var dataPointInfo in platformData)
				x.Add(new DataPoint($"{dataPointInfo.PlatformInfo.Device_Type}", dataPointInfo.Count, 0));
			return x;
		}

		public List<DataPoint> Diagram_Years_20th()
		{
			return Calculate_for_years(2029, "Years 20th");
		}

		public List<DataPoint> Diagram_Years_10th()
		{
			return Calculate_for_years(2019, "Years 10th");
		}

		public List<DataPoint> Diagram_Years_00th()
		{
			return Calculate_for_years(2009, "Years 00th");
		}

		public List<DataPoint> Diagram_Years_90th()
		{
			return Calculate_for_years(1999, "Years 90th");
		}

		public List<DataPoint> Diagram_Years_Average()
		{
			var decades = new List<(int Year, string Title)>
			{
				(2029, "20th"),
				(2019, "10th"),
				(2009, "00th"),
				(1999, "90th")
			};
			List<DataPoint> x = decades.Select(decade => Calculate_for_decades(decade.Year, decade.Title)).ToList();		

			return x;
		}

		public List<DataPoint> Diagram_Serie_Count()
		{
			List<DataPoint> x = new List<DataPoint>();			
			var listgame = _get_List_Repository.GetTable_game();
			int count = _get_Count_Repository.GetCount_serie();

			for (int i = 1; i < count; i++)
			{
				int countWalkt = listgame.Where(e => e.Serie == i).Count();
				if (countWalkt >= 10)
					x.Add(new DataPoint($"{_get_One_Repository.GetNameOfSerieByID(i)}", countWalkt, 0));
			}			
			return x;
		}

        public List<DataPoint> Diagram_Years_90th_to_20th()
        {
            return Calculate_for_all_years();
        }

        public List<DataPoint> Diagram_Languages()
        {
            List<Language> language = _get_List_Repository.GetTable_language();
			return new List<DataPoint>()
            {
                new DataPoint(language[0].Name, _get_Count_Repository.GetCount_gamelanguage_ByOneLanguage(language[0].ID), 0),
                new DataPoint(language[1].Name, _get_Count_Repository.GetCount_gamelanguage_ByOneLanguage(language[1].ID), 0),
                new DataPoint(language[2].Name, _get_Count_Repository.GetCount_gamelanguage_ByOneLanguage(language[2].ID), 0),
                new DataPoint(language[3].Name, _get_Count_Repository.GetCount_gamelanguage_ByOneLanguage(language[3].ID), 0)
            };
        }

        public List<DataPoint> Calculate_for_years(int i, string title)
		{            
            return _get_List_Repository.GetOneDecadeWithGameCount(i)
                .Select(dgc => new DataPoint(dgc.Year, dgc.GameCount, 0))
                .ToList();
        }

		public DataPoint Calculate_for_decades(int i, string title)
		{
			return new DataPoint(title, _get_Count_Repository.GetGameCountForDecade(i), 0);
		}

        public List<DataPoint> Calculate_for_all_years()
        {           
            return _get_List_Repository.GetDecadesWithGameCount()
                .Select(dgc => new DataPoint(dgc.Decade, dgc.GameCount, dgc.GameCount2))
                .ToList();
        }
    }
}
