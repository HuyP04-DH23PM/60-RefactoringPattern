using System;

public class BannerBefore
{
    private string platform;
    private string browser;
    private int resize;

    public BannerBefore(string platform, string browser, int resize)
    {
        this.platform = platform;
        this.browser = browser;
        this.resize = resize;
    }

    public void RenderBanner()
    {
        if ((platform.ToUpper().IndexOf("MAC") > -1) &&
            (browser.ToUpper().IndexOf("IE") > -1) &&
            wasInitialized() && resize > 0)
        {
            Console.WriteLine("Render banner...");
        }
    }

    private bool wasInitialized()
    {
        return true;
    }
}
