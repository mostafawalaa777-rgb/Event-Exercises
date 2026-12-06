
using System;
public class NewsArticle
{
   public string Titel;
    public string Content; 

    public NewsArticle(string Title,string Content)
    {
        this.Titel = Title;
        this.Content = Content; 
    }
}

public class NewsPublisher
{
    public event EventHandler<NewsArticle> NewNewsPublished;

    public void PublishNews (string Title, string Content)
    {
        var Artical = new NewsArticle(Title, Content);
        OnNewNewsPublished(Artical);
    }
    protected virtual void OnNewNewsPublished (NewsArticle Article)
    {
        NewNewsPublished?.Invoke(this, Article);
    }

}

public class NewsSubscriber
{

    public string Name;
    public NewsSubscriber(string Name)
    {
        this.Name = Name;
    }
    public void subscribe(NewsPublisher publisher)
    {
        publisher.NewNewsPublished += HandleNewNews;
    }
    public void Unsubscribe(NewsPublisher publisher)
    {
        publisher.NewNewsPublished -= HandleNewNews;
    }
   
    public void HandleNewNews(object sender, NewsArticle article  )
    {
        Console.WriteLine($"{Name} Receved a news article :");
        Console.WriteLine($"Title : {article.Titel} ");
        Console.WriteLine($"Content : {article.Content}");
        Console.WriteLine();
    }
}

public class Program()
{
    static void Main ()
    {
        NewsPublisher publisher = new NewsPublisher();
        NewsSubscriber subscriber1 = new NewsSubscriber("subscriber1");

       subscriber1.subscribe( publisher );

        NewsSubscriber subscriber2 = new NewsSubscriber("subscriber2");
        subscriber2.subscribe(publisher);
        Console.WriteLine("All Subscribed");
        publisher.PublishNews("Walaa", "I finished course 15 let learn basics in DataBase");
        publisher.PublishNews("Mohmmad", "I tought Basics Object Oriented to c#");


        subscriber1.Unsubscribe(publisher);
        Console.WriteLine("\n\nOnly subscriber2 Subscribed");
        publisher.PublishNews("Mohmmad", "I tought digrams to DataBase");


        subscriber2.Unsubscribe(publisher);
        Console.WriteLine("No subscriber Subscribed");
        publisher.PublishNews("Walaa", "I finished course 15 let learn basics in DataBase");
        publisher.PublishNews("Mohmmad", "I tought Basics Object Oriented to c#");
        publisher.PublishNews("Mohmmad", "I tought digrams to DataBase");

        Console.ReadLine();
    }
}