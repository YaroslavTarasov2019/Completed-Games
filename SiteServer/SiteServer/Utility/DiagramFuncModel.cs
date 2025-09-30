using SiteServer.DataBaseModel;
using SiteServer.Model;
using SiteServer.Repository.Get_List_Repository;
using SiteServer.Repository.Get_One_Repository;

namespace SiteServer.Utility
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

        public List<DataPoint> Button11_Click()
        {
            List<DataPoint> x = new List<DataPoint>();            
			var countryData = _get_List_Repository.GetCountriesWithPublishersCount(10); 
            foreach (var data in countryData)
                x.Add(new DataPoint(data.Country.Name, data.PublisherCount));            
            return x;
        }

        public List<DataPoint> Button12_Click()
		{
            List<DataPoint> x = new List<DataPoint>();            
			var countryData = _get_List_Repository.GetCountriesWithDevelopersCount(10); 
            foreach (var data in countryData)
                x.Add(new DataPoint(data.Country.Name, data.DeveloperCount));
            return x;
        }

		public List<DataPoint> Button13_Click(int player)
		{
			List<DataPoint> x = new List<DataPoint>();			
			var gameData = _get_List_Repository.GetGradeWithGameCountByPlayer(player);
            foreach (var data in gameData)
				x.Add(new DataPoint($"{data.Grade} grade", data.GameCount));	
			return x;
		}

		public List<DataPoint> Button15_Click()
		{
            return new List<DataPoint>()
            {
                new DataPoint("Yaroslav", _get_Count_Repository.GetCountGamesForGradeByPlayer(4)),
                new DataPoint("Denys", _get_Count_Repository.GetCountGamesForGradeByPlayer(3))
            };
        }

		public List<DataPoint> Button16_Click()
		{
			List<DataPoint> x = new List<DataPoint>();			
			var platformData = _get_List_Repository.GetPlatformWithGameCountByPlayer();
			foreach (var dataPointInfo in platformData)
				x.Add(new DataPoint($"{dataPointInfo.PlatformInfo.Name} + {dataPointInfo.PlatformInfo.Emulator} + {dataPointInfo.PlatformInfo.Version}", dataPointInfo.Count));
			return x;
		}

		public List<DataPoint> Button17_Click()
		{
			return Calculate_for_years(2029, "Years 20th");
		}

		public List<DataPoint> Button18_Click()
		{
			return Calculate_for_years(2019, "Years 10th");
		}

		public List<DataPoint> Button19_Click()
		{
			return Calculate_for_years(2009, "Years 00th");
		}

		public List<DataPoint> Button20_Click()
		{
			return Calculate_for_years(1999, "Years 90th");
		}

		public List<DataPoint> Button21_Click()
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

		public List<DataPoint> Button22_Click()
		{
			List<DataPoint> x = new List<DataPoint>();			
			var listgame = _get_List_Repository.GetTable_listgame();
			int count = _get_Count_Repository.GetCount_serie();

			for (int i = 1; i < count; i++)
			{
				int countWalkt = listgame.Where(e => e.Serie == i).Count();
				if (countWalkt >= 10)
					x.Add(new DataPoint($"{_get_One_Repository.GetNameOfSerieByID(i)}", countWalkt));
			}			
			return x;
		}

        public List<DataPoint> Button23_Click()
        {
            return Calculate_for_all_years();
        }

        public List<DataPoint> Button24_Click()
        {
            List<Language> language = _get_List_Repository.GetTable_language();
			return new List<DataPoint>()
            {
                new DataPoint(language[0].Name, _get_Count_Repository.GetCount_gamelanguage_ByOneLanguage(language[0].ID)),
                new DataPoint(language[1].Name, _get_Count_Repository.GetCount_gamelanguage_ByOneLanguage(language[1].ID)),
                new DataPoint(language[2].Name, _get_Count_Repository.GetCount_gamelanguage_ByOneLanguage(language[2].ID)),
                new DataPoint(language[3].Name, _get_Count_Repository.GetCount_gamelanguage_ByOneLanguage(language[3].ID))
            };
        }

        public List<DataPoint> Calculate_for_years(int i, string title)
		{            
            return _get_List_Repository.GetOneDecadeWithGameCount(i)
                .Select(dgc => new DataPoint(dgc.Year, dgc.GameCount))
                .ToList();
        }

		public DataPoint Calculate_for_decades(int i, string title)
		{
			return new DataPoint(title, _get_Count_Repository.GetGameCountForDecade(i));
		}

        public List<DataPoint> Calculate_for_all_years()
        {           
            return _get_List_Repository.GetDecadesWithGameCount()
                .Select(dgc => new DataPoint(dgc.Decade, dgc.GameCount))
                .ToList();
        }
    }
}
