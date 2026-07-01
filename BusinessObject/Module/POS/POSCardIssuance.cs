namespace BusinessObject.Module.POS
{
    public class POSCardIssuance
    {
        public Entity.POSCardIssuance POSCardIssuances { get; set; }
        public bool isChecked { get; set; }
        public int DropId { get; set; }
        public string DropVal { get; set; }
        public bool CheckPoint { get; set; }
    }
}