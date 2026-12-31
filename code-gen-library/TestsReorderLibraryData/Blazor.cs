//begin imports
using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
//end imports

public class TestsReorderLibraryData
{
	//begin eventHandler
	//WPF: System.Func<IList, JObject, object>
	// Returns a new list holding the same items as the reference's current data, arranged in
	// options["order"]: entry i of the result is item order[i] of the current data. The items
	// are not copied, so anything that tracks them by identity (selection or pinning without a
	// primary key) still refers to them once the new list is assigned in place of the old one.
	public object TestsReorderLibraryData(IList origData, JObject options)
	{
		var order = options["order"] as JArray;
		if (origData == null || order == null)
		{
			throw new ArgumentException("TestsReorderLibraryData needs the current data and an order array");
		}
		var items = new List<object>();
		foreach (var item in origData)
		{
			items.Add(item);
		}
		var ret = new List<object>();
		foreach (var index in order.ToObject<List<int>>())
		{
			ret.Add(items[index]);
		}
		return ret;
	}
	//end eventHandler
}
