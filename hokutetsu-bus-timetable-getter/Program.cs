//参考: https://qiita.com/iceblue/items/4026944190f566c58c0c
using hokutetsu_bus_timetable_getter;
using Spire.Pdf;
using Spire.Pdf.Utilities;
using System.Reflection.PortableExecutable;
using System.Text;
using static hokutetsu_bus_timetable_getter.Funcs;


//////////pdf2csv

//var pdf = new PdfDocument();

////var files = new string[] { @"C:\Users\proje\Downloads\Kanazawa-Univ-and-Higashikanazawa_20260315.pdf",
////    @"C:\Users\proje\Downloads\Nishikanazawa_20260315.pdf", @"C:\Users\proje\Downloads\Shiritsubyoin_20260315_ver2.pdf" };
//var files = new string[] { @"C:\Users\proje\Downloads\Kanazawa-Univ-and-Higashikanazawa_20260315.pdf" };

//foreach (var file in files)
//{
//    var dir = "output\\" + file.Split("\\").Last().Replace(".pdf", "");
//    pdf.LoadFromFile(file);
//    var tableExtractor = new PdfTableExtractor(pdf);
//    for (var i = 0; i < pdf.Pages.Count; i++)
//    {
//        var tables = tableExtractor.ExtractTable(i);
//        if (tables != null)
//        {
//            for (var j = 0; j < tables.Length; j++)
//            {
//                var table = tables[j];
//                var csv = "";
//                for (var k = 0; k < table.GetRowCount(); k++)
//                {
//                    for (var l = 0; l < table.GetColumnCount(); l++)
//                    {
//                        var cellText = table.GetText(k, l);
//                        var cleanText = cellText.Replace("\r\n", "").Replace("\n", "");

//                        if (l < table.GetColumnCount() - 1)
//                            csv += cleanText + ",";
//                        else
//                            csv += cleanText;
//                    }
//                    csv += "\n";
//                }
//                Directory.CreateDirectory(dir);
//                File.WriteAllText(dir + $"\\P{i + 1}-T{j + 1}.csv", csv, Encoding.UTF8);
//            }
//        }
//    }
//    pdf.Close();
//}
//return;


var ttst2id_raw = File.ReadAllLines("tt-busstop2num.csv").Skip(1).Select(line => line.Split(",")).ToArray();
var ttst2id = ttst2id_raw.ToDictionary(item => item[0], item => new string[] { item[1], item[2] });

var id2st_raw = File.ReadAllLines("num2busstop.csv").Skip(1).Select(line => line.Split(",")).ToArray();
var id2st = new Dictionary<string, Dictionary<string, string[]>>();
foreach (var item in id2st_raw)
{
    if (id2st.TryGetValue(item[0], out Dictionary<string, string[]>? value))
        value[item[1]] = [item[0], item[1], item[2], item[3]];
    else
        id2st[item[0]] = new Dictionary<string, string[]>()
        {
            { item[1], [item[0], item[1], item[2], item[3]] }
        };
}
var r2st = id2st.Select(x => x.Value);


var data = File.ReadAllLines(@"raw\Kanazawa-Univ-and-Higashikanazawa_20260315\dir1-dia1.csv").Select(line => line.Split(",")).ToArray();

var header = data[0];

var stopsInfo = new List<string[]>();
foreach (var item in header.Skip(1))
{
    var ttst2id_item = ttst2id[item];
    var id2st_item = id2st[ttst2id_item[0]];
    var id2st_item2 = id2st_item[ttst2id_item[1]];


    stopsInfo.Add(id2st_item2);
}


var busData = new C_BusData();

foreach (var line in data.Skip(1))
{
    var comment = line[0];
    var startStop = "";
    var endStop = "";


    var _stops = new List<C_BusData.C_Route.C_Bus.C_Stop>();
    var r = 0;
    foreach (var item in line.Skip(1))
    {
        if (item == "" || item == "----") ;
        else
        {
            if (startStop == "")
                startStop = item;
            endStop = item;

            var time = item.Insert(item.Length - 2, ":");

            var stop = new C_BusData.C_Route.C_Bus.C_Stop()
            {
                Name = stopsInfo[r][2],
                Num = stopsInfo[r][0],
                IdID = stopsInfo[r][1],
                Time = time,

            };
            _stops.Add(stop);
        }
        r++;
    }

    var stops = _stops.ToArray();



    var number = "";
    if (TryGetStopTime2(stops, "東金沢駅", out _))
        number = "99";
    else if (TryGetStopTime2(stops, "旭町", out _))
        number = "94";
    else if (TryGetStopTime2(stops, "鈴見台二丁目", out _))
        number = "93";
    else if (TryGetStopTime2(stops, "鈴見町", out _))
        number = "97";



    var bus = new C_BusData.C_Route.C_Bus()
    {
        Start = stops.First().Name,
        Destination = stops.Last().Name,
        IsRapid = line[0] == "快速",
        IsNotServiceDuringVacation = line[0].Contains("学期休み期間、運休"),
        Stops = stops
    };

    if (busData.ContainsNumber(number))
    {
        var route = busData.Routes.First(x => x.Number == number);
        route.Buses_Dir1 = [.. route.Buses_Dir1, bus];
    }
    else
    {
        var route = new C_BusData.C_Route()
        {
            Number = number,
            Buses_Dir1 = [bus],
            Buses_Dir2 = []
        };
        busData.Routes = [.. busData.Routes, route];
    }
}

Console.WriteLine();
