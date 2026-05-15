using System;
using System.Collections.Generic;
using System.Text;
using static hokutetsu_bus_timetable_getter.C_BusData.C_Route;
using static hokutetsu_bus_timetable_getter.C_BusData.C_Route.C_Bus;

namespace hokutetsu_bus_timetable_getter
{
    internal class Funcs
    {
        internal static string GetStopTime(C_Stop[] stops, string target)
        {
            foreach (var stop in stops)
                if (stop.Name == target)
                    return stop.Time;
            throw new Exception("見つかりませんでした");
        }

        internal static bool TryGetStopTime(C_Stop[] stops, string target, out string time)
        {
            foreach (var stop in stops)
                if (stop.Name == target)
                {
                    time = stop.Time;
                    return true;
                }
            time = "";
            return false;
        }

        internal static bool TryGetStopTime2(C_Stop[] stops, string target, out string time)
        {
            foreach (var stop in stops)
                if (stop.Name == target)
                {
                    if (stop.Time == "" || stop.Time == "----")
                    {
                        time = "";
                        return false;
                    }
                    else
                    {
                        time = stop.Time;
                        return true;
                    }
                }
            time = "";
            return false;
        }
    }
}
