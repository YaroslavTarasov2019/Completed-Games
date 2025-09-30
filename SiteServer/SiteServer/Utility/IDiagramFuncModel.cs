using SiteServer.Contexts;
using SiteServer.Model;
using SiteServer.Repository.Get_List_Repository;
using System.Collections.Generic;

namespace SiteServer.Utility
{
	public interface IDiagramFuncModel
	{
		List<DataPoint> Button11_Click();
		List<DataPoint> Button12_Click();
		List<DataPoint> Button13_Click(int player);
		List<DataPoint> Button15_Click();
		List<DataPoint> Button16_Click();
		List<DataPoint> Button17_Click();
		List<DataPoint> Button18_Click();
		List<DataPoint> Button19_Click();
		List<DataPoint> Button20_Click();
		List<DataPoint> Button21_Click();
		List<DataPoint> Button22_Click();
		List<DataPoint> Button23_Click();
		List<DataPoint> Button24_Click();
		List<DataPoint> Calculate_for_years(int i, string title);
		DataPoint Calculate_for_decades(int i, string title);
		List<DataPoint> Calculate_for_all_years();
    }
}
