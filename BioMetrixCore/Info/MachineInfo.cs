using System;

namespace BioMetrixCore
{
    public class MachineInfo
    {
        public int MachineNum { get; set; }
        public int EMPLID { get; set; }
       
        public string DateOnlyRecord
        {
            get { return DateTime.Parse(DateTimeRecord).ToString("yyyy-MM-dd"); }
        }
        public string Time
        {
            get { return DateTime.Parse(DateTimeRecord).ToString("HH:mm:ss"); }
        }
        public string DateTimeRecord { get; set; }
        //public DateTime TimeOnlyRecord
        //{
        //    get { return DateTime.Parse(DateTime.Parse(DateTimeRecord).ToString("hh:mm:ss")); }
        //}

        public string bType { get; set; }
        public string bF1 { get; set; }
        public string bF2 { get; set; }


    }
}
