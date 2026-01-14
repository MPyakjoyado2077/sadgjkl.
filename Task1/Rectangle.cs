public class Rectangle{
    public int Width{get;set;}
    public int Height{get;set;}
    public string Color{get;set;}=string.Empty;
    public Rectangle(int width, int height)
    {
        this.Width=width;
        this.Height=height;
    }
    public int GetArea()
    {
        int S=Width*Height;
        return S;
    }
    public int GetPerimeter()
    {
        int P=(Width+Height)*2;
        return P;
    }
    
}