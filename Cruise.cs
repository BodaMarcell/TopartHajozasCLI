class Cruise
{
    public DateTime Date { get; set; }
    public string Name { get; set; }
    public string Dockyard { get; set; }
    public double Distance { get; set; }
    public int Minutes { get; set; }
    public int PassangersCount { get; set; }
    public string Capitan { get; set; }

    public override string ToString() =>
        $"\tDátum: {Date}\n" +
        $"\tJáratneve: {Name}\n" +
        $"\tAz indulás kikötője: {Dockyard}\n" +
        $"\tTáv(km): {Distance}\n" +
        $"\tMenetidő(perc): {Minutes}\n" +
        $"\tUtasokszáma: {PassangersCount}db\n" +
        $"\tKapitány neve: {Capitan}";
}