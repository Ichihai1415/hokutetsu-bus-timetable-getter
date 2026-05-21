//参考: https://qiita.com/iceblue/items/4026944190f566c58c0c
using hokutetsu_bus_timetable_getter;
using Spire.Pdf;
using Spire.Pdf.Utilities;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using static hokutetsu_bus_timetable_getter.Funcs;


//////////pdf2csv

var files_pdf = Directory.GetFiles("pdf");

# if true
//# if false

var pdf = new PdfDocument();


foreach (var file in files_pdf)
{
    var dir = "output\\" + file.Split("\\").Last().Replace(".pdf", "");
    pdf.LoadFromFile(file);
    var tableExtractor = new PdfTableExtractor(pdf);
    var dir_t = 1;
    var dia_t = 1;
    for (var i = 0; i < pdf.Pages.Count; i++)
    {
        var tables = tableExtractor.ExtractTable(i);
        if (tables != null)
        {
            for (var j = 0; j < tables.Length; j++)
            {
                var table = tables[j];
                var csv = "";
                for (var k = 0; k < table.GetRowCount(); k++)
                {
                    for (var l = 0; l < table.GetColumnCount(); l++)
                    {
                        var cellText = table.GetText(k, l);
                        var cleanText = cellText.Replace("\r\n", "").Replace("\n", "");

                        if (l < table.GetColumnCount() - 1)
                            csv += cleanText + ",";
                        else
                            csv += cleanText;
                    }
                    csv += "\n";
                }
                Directory.CreateDirectory(dir);
                if (file.Contains("Shiritsubyoin"))
                    dir_t = 2;
                Console.WriteLine($"{i}, {j} -> {dir_t}, {dia_t}");
                File.WriteAllText(dir + $"\\dir{dir_t}-dia{dia_t}.csv", csv, Encoding.UTF8);
                dia_t = dir_t == 2 ? 2 : dia_t;
                dir_t = dir_t == 2 ? 1 : 2;
            }
        }
    }
    pdf.Close();
}
//return;

#endif

var ttst2id_raw = File.ReadAllLines("tt-busstop2num.csv").Skip(1).Select(line => line.Split(",")).ToArray();
var ttst2id = ttst2id_raw.ToDictionary(item => item[0], item => new string[] { item[1], item[2] });

var id2st_raw_st = File.ReadAllText("num2busstop.csv");//各バス停で名前を使わずIDにするとき
var id2st_raw = id2st_raw_st.Replace("\r", "").Split("\n", StringSplitOptions.RemoveEmptyEntries).Skip(1).Select(line => line.Split(",")).ToArray();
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


var busData = new C_BusData()
{
    Update = files_pdf[0].Replace(".pdf", "").Split('_')[1],
    //Num2BusStop = id2st_raw_st
};

var files_dirs = Directory.GetDirectories("output");
foreach (var file_dir in files_dirs)
    for (var dir = 1; dir < 3; dir++)
        for (var dia = 1; dia < 3; dia++)
        {
            var filename = $"{file_dir}\\dir{dir}-dia{dia}.csv";
            if (!File.Exists(filename))
            {
                Console.WriteLine("ファイルがありません：" + filename);
                continue;
            }
            var dirB = dir == 1;
            var diaB = dia == 1;

            var data = File.ReadAllLines(filename).Select(line => line.Split(",")).ToArray();

            var header = data[0];

            var stopsInfo = new List<string[]>();
            foreach (var item in header.Skip(1))
            {
                var ttst2id_item = ttst2id[item];
                var id2st_item = id2st[ttst2id_item[0]];
                var id2st_item2 = id2st_item[ttst2id_item[1]];


                stopsInfo.Add(id2st_item2);
            }


            foreach (var line in data.Skip(1))
            {
                var comment = line[0];
                var startStop = "";
                var endStop = "";


                var stops = Array.Empty<C_BusData.C_Route.C_Bus.C_Stop>();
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
                            NameAppend = stopsInfo[r][3].Replace("\r\n", ""),
                            Num = stopsInfo[r][0],
                            IdID = stopsInfo[r][1],
                            Time = time,

                        };
                        stops = [.. stops, stop];
                    }
                    r++;
                }



                var number = "";
                if (TryGetStopTime2(stops, "東金沢駅", out _))
                    number = "99";
                else if (TryGetStopTime2(stops, "西金沢", out _))
                    if (dirB)
                        number = "53";
                    else
                        number = "96";
                else if (TryGetStopTime2(stops, "合同庁舎", out _))//香林坊止まり
                    number = "96";
                else if (file_dir.Contains("Shiritsubyoin"))
                    number = "0_Shiritsubyoin";
                else if (TryGetStopTime2(stops, "旭町", out _))
                    number = "94";
                else if (TryGetStopTime2(stops, "鈴見台二丁目", out _))
                    number = "93";
                else if (TryGetStopTime2(stops, "鈴見町", out _))
                    number = "97";
                else if (file_dir.Contains("Kanazawa-Univ-and-Higashikanazawa"))
                    number = "0_Kanazawa-Univ";


                var bus = new C_BusData.C_Route.C_Bus()
                {
                    Start = stops.First().Name,
                    StartAppend = stops.First().NameAppend,
                    StartNum = stops.First().Num,
                    StartIdID = stops.First().IdID,
                    StartTime = stops.First().Time,
                    Destination = stops.Last().Name,
                    DestinationAppend = stops.Last().NameAppend,
                    DestinationNum = stops.Last().Num,
                    DestinationIdID = stops.Last().IdID,
                    DestinationTime = stops.Last().Time,
                    IsRapid = line[0] == "快速",
                    IsNotServiceDuringVacation = line[0].Contains("学期休み期間、運休"),
                    Stops = stops
                };

                if (busData.ContainsNumber(number))
                {
                    var route = busData.Routes.First(x => x.Number == number);
                    if (dirB)
                        if (diaB)
                            route.Buses_Dir1_Dia1 = [.. route.Buses_Dir1_Dia1, bus];
                        else
                            route.Buses_Dir1_Dia2 = [.. route.Buses_Dir1_Dia2, bus];
                    else
                        if (diaB)
                            route.Buses_Dir2_Dia1 = [.. route.Buses_Dir2_Dia1, bus];
                        else
                            route.Buses_Dir2_Dia2 = [.. route.Buses_Dir2_Dia2, bus];
                }
                else
                {
                    var route = new C_BusData.C_Route()
                    {
                        Number = number,
                        Buses_Dir1_Dia1 = [],
                        Buses_Dir1_Dia2 = [],
                        Buses_Dir2_Dia1 = [],
                        Buses_Dir2_Dia2 = []
                    };
                    if (dirB)
                        if (diaB)
                            route.Buses_Dir1_Dia1 = [bus];
                        else
                            route.Buses_Dir1_Dia2 = [bus];
                    else
                        if (diaB)
                            route.Buses_Dir2_Dia1 = [bus];
                        else
                            route.Buses_Dir2_Dia2 = [bus];
                    busData.Routes = [.. busData.Routes, route];
                }

            }

        }

File.WriteAllText("output\\bus_data.json", Regex.Unescape(JsonSerializer.Serialize(busData)));
Console.WriteLine();
