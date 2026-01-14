public class Country
{
    private string _name;
    private string _capital;
    private int _population;
    private string _officalLanguage;
    public Country(string name , string capital , int population , string officalLanguage)
    {   _name = name;
        _capital = capital;
        _population = population;
        _officalLanguage = officalLanguage;}
    public void SetCountry(string country)
    {_name = country;}
    public string GetCountry()
    {return _name;}
    public void SetCapital(string capital)
    {_capital = capital;}
    public string GetCaptial()
    {return _capital;}
    public void SetPopulation(int population)
    {_population = population;}
    public int GetPopulation()
    {return _population;}
    public void SetOfficalLanguage(string officalLnaguage)
    {_officalLanguage = officalLnaguage;}
    public string GetOfficalLanguage()
    {return _officalLanguage;}
}