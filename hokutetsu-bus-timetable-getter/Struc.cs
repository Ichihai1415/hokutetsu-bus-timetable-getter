using System.Text.Json.Serialization;

namespace hokutetsu_bus_timetable_getter
{
    public class C_BusData
    {
        public required string Update { get; set; }



        public C_Route[] Routes { get; set; } = [];

        //public required string Num2BusStop { get; set; }

        public bool ContainsNumber(string number)
        {
            foreach (var route in Routes)
                if (route.Number == number)
                    return true;
            return false;
        }

        public class C_Route
        {
            public required string Number { get; set; }

            public C_Bus[] Buses_Dir1_Dia1 { get; set; } = [];
            public C_Bus[] Buses_Dir2_Dia1 { get; set; } = [];
            public C_Bus[] Buses_Dir1_Dia2 { get; set; } = [];
            public C_Bus[] Buses_Dir2_Dia2 { get; set; } = [];

            public class C_Bus
            {

                public required string Start { get; set; }
                public required string StartAppend { get; set; }
                public required string StartNum { get; set; }

                public required string StartIdID { get; set; }
                public required string StartTime { get; set; }


                public required string Destination { get; set; }
                public required string DestinationAppend { get; set; }
                public required string DestinationNum { get; set; }

                public required string DestinationIdID { get; set; }
                public required string DestinationTime { get; set; }

                public required bool IsRapid { get; set; }

                /// <summary>
                /// 学期休み中運休
                /// </summary>
                public required bool IsNotServiceDuringVacation { get; set; }


                public required C_Stop[] Stops { get; set; } = [];
                public class C_Stop
                {
                    //[JsonIgnore]
                    //public string Name { get; set; } = "";
                    public required string Name { get; set; }
                    public required string NameAppend { get; set; }

                    /// <summary>
                    /// 独自バス停番号
                    /// </summary>
                    public required string Num { get; set; }

                    /// <summary>
                    /// 同名バス停識別ID
                    /// </summary>
                    public required string IdID { get; set; }

                    public required string Time { get; set; }

                }
            }
        }
    }
}