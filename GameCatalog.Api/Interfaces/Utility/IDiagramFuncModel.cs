using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Utility
{
	public interface IDiagramFuncModel
	{
		List<DataPoint> Diagram_Country_and_Publishers();
		List<DataPoint> Diagram_Country_and_Developers();
		List<DataPoint> Diagram_Grades_and(int player);
		List<DataPoint> Diagram_Yaroslav_and_Denys();
		List<DataPoint> Diagram_Platforms();
		List<DataPoint> Diagram_Platforms_Device_Type();
		List<DataPoint> Diagram_Years_20th();
		List<DataPoint> Diagram_Years_10th();
		List<DataPoint> Diagram_Years_00th();
		List<DataPoint> Diagram_Years_90th();
		List<DataPoint> Diagram_Years_Average();
		List<DataPoint> Diagram_Serie_Count();
		List<DataPoint> Diagram_Years_90th_to_20th();
		List<DataPoint> Diagram_Languages();
		List<DataPoint> Calculate_for_years(int i, string title);
		DataPoint Calculate_for_decades(int i, string title);
		List<DataPoint> Calculate_for_all_years();
    }
}
