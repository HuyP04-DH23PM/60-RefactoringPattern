using System;

public class BannerAfter
{
    private string platform;
    private string browser;
    private int resize;

    public BannerAfter(string platform, string browser, int resize)
    {
        this.platform = platform;
        this.browser = browser;
        this.resize = resize;
    }

    public void RenderBanner()
    {
        bool isMacOs = platform.ToUpper().IndexOf("MAC") > -1;
        bool isIE = browser.ToUpper().IndexOf("IE") > -1;
        bool wasResized = resize > 0;

        if (isMacOs && isIE && wasInitialized() && wasResized)
        {
            Console.WriteLine("Render banner...");
        }
    }

    private bool wasInitialized()
    {
        return true;
    }
}
