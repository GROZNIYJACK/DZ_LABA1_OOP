using System;
using System.Collections.Generic;

public class RgbaPixel
{
    public byte Red { get; }
    public byte Green { get; }
    public byte Blue { get; }
    public float Alpha { get; }

    public RgbaPixel(int red, int green, int blue, float alpha)
    {
        Red = (byte)Math.Clamp(red, 0, 255);
        Green = (byte)Math.Clamp(green, 0, 255);
        Blue = (byte)Math.Clamp(blue, 0, 255);
        Alpha = Math.Clamp(alpha, 0f, 1f);
    }

    public override string ToString()
    {
        string alphaStr = Alpha == (int)Alpha
            ? ((int)Alpha).ToString()
            : Alpha.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

        return $"rgba({Red}, {Green}, {Blue}, {alphaStr})";
    }

    public string ToHex()
    {
        int alphaInt = (int)Math.Round(Alpha * 255);
        return $"#{Red:X2}{Green:X2}{Blue:X2}{alphaInt:X2}";
    }

    public static RgbaPixel operator +(RgbaPixel a, RgbaPixel b)
    {
        return new RgbaPixel(
            a.Red + b.Red,
            a.Green + b.Green,
            a.Blue + b.Blue,
            a.Alpha + b.Alpha
        );
    }

    public static RgbaPixel operator -(RgbaPixel a, RgbaPixel b)
    {
        return new RgbaPixel(
            a.Red - b.Red,
            a.Green - b.Green,
            a.Blue - b.Blue,
            a.Alpha - b.Alpha
        );
    }

    public static RgbaPixel operator *(RgbaPixel a, RgbaPixel b)
    {
        return new RgbaPixel(
            a.Red * b.Red / 255,
            a.Green * b.Green / 255,
            a.Blue * b.Blue / 255,
            a.Alpha * b.Alpha
        );
    }

    public static RgbaPixel operator *(RgbaPixel a, float scalar)
    {
        return new RgbaPixel(
            (int)(a.Red * scalar),
            (int)(a.Green * scalar),
            (int)(a.Blue * scalar),
            a.Alpha * scalar
        );
    }

    public static RgbaPixel operator *(float scalar, RgbaPixel a)
    {
        return a * scalar;
    }

    public static RgbaPixel operator /(RgbaPixel a, float scalar)
    {
        if (scalar == 0)
            throw new DivideByZeroException("Нельзя делить на ноль!");

        return new RgbaPixel(
            (int)(a.Red / scalar),
            (int)(a.Green / scalar),
            (int)(a.Blue / scalar),
            a.Alpha / scalar
        );
    }

    public static bool operator ==(RgbaPixel a, RgbaPixel b)
    {
        if (a is null && b is null) return true;
        if (a is null || b is null) return false;

        return a.Red == b.Red &&
               a.Green == b.Green &&
               a.Blue == b.Blue &&
               Math.Abs(a.Alpha - b.Alpha) < 0.001f;
    }

    public static bool operator !=(RgbaPixel a, RgbaPixel b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj) => this == (obj as RgbaPixel);
    public override int GetHashCode() => HashCode.Combine(Red, Green, Blue, Alpha);
}



public interface ISubscriber
{
    void GetNews(string article);
}

public interface IPublisher
{
    void Subscribe(ISubscriber subscriber);
    void Unsubscribe(ISubscriber subscriber);
    void NotifyAll(string article);
}

public class NewsPublisher : IPublisher
{
    private List<ISubscriber> subscribers = new List<ISubscriber>();

    public void Subscribe(ISubscriber subscriber)
    {
        subscribers.Add(subscriber);
        Console.WriteLine("[Издатель] Новый подписчик добавлен.");
    }

    public void Unsubscribe(ISubscriber subscriber)
    {
        subscribers.Remove(subscriber);
        Console.WriteLine("[Издатель] Подписчик удалён.");
    }

    public void NotifyAll(string article)
    {
        Console.WriteLine($"\n[Издатель] Публикуем: \"{article}\"");
        foreach (ISubscriber subscriber in subscribers)
        {
            subscriber.GetNews(article);
        }
    }

    public void PublishArticle(string article)
    {
        NotifyAll(article);
    }
}
public class EmailSubscriber : ISubscriber
{
    private string emailAddress;

    public EmailSubscriber(string emailAddress)
    {
        this.emailAddress = emailAddress;
    }

    public void GetNews(string article)
    {
        Console.WriteLine($"  [Email → {emailAddress}]: {article}");
    }
}
public class SmsSubscriber : ISubscriber
{
    private string phoneNumber;

    public SmsSubscriber(string phoneNumber)
    {
        this.phoneNumber = phoneNumber;
    }

    public void GetNews(string article)
    {
        Console.WriteLine($"  [SMS → {phoneNumber}]: {article}");
    }
}

public class PushSubscriber : ISubscriber
{
    private string deviceName;

    public PushSubscriber(string deviceName)
    {
        this.deviceName = deviceName;
    }

    public void GetNews(string article)
    {
        Console.WriteLine($"  [Push → {deviceName}]: {article}");
    }
}


public class TreeNode
{
    public string Value { get; }

    public List<TreeNode> Children { get; }

    public TreeNode(string value)
    {
        Value = value;
        Children = new List<TreeNode>();
    }

    public void AddChild(TreeNode child)
    {
        Children.Add(child);
    }

    public void PrintAll(string indent = "")
    {
        Console.WriteLine(indent + Value);

        if (Children.Count == 0)
            return;

        foreach (TreeNode child in Children)
        {
            child.PrintAll(indent + "  ");
        }
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("  ЗАДАНИЕ 1: RGBA-ПИКСЕЛИ");

        RgbaPixel pixel1 = new RgbaPixel(100, 150, 200, 0.8f);
        RgbaPixel pixel2 = new RgbaPixel(50, 50, 55, 0.5f);

        Console.WriteLine("Пиксель 1:       " + pixel1);
        Console.WriteLine("Пиксель 1 (HEX): " + pixel1.ToHex());
        Console.WriteLine("Пиксель 2:       " + pixel2);
        Console.WriteLine();

        Console.WriteLine("pixel1 + pixel2  = " + (pixel1 + pixel2));
        Console.WriteLine("pixel1 - pixel2  = " + (pixel1 - pixel2));
        Console.WriteLine("pixel1 * pixel2  = " + (pixel1 * pixel2));
        Console.WriteLine("pixel1 * 0.5     = " + (pixel1 * 0.5f));
        Console.WriteLine("pixel1 / 2       = " + (pixel1 / 2f));

        RgbaPixel clamped = new RgbaPixel(300, -10, 255, 1.5f);
        Console.WriteLine("\nClamp-тест (300, -10, 255, 1.5) = " + clamped);

        RgbaPixel pixelA = new RgbaPixel(10, 20, 30, 0.5f);
        RgbaPixel pixelB = new RgbaPixel(10, 20, 30, 0.5f);
        RgbaPixel pixelC = new RgbaPixel(0, 0, 0, 1.0f);
        Console.WriteLine("\npixelA == pixelB: " + (pixelA == pixelB)); 
        Console.WriteLine("pixelA != pixelC: " + (pixelA != pixelC));
        Console.WriteLine("\n" + new RgbaPixel(0, 0, 255, 0.5f));
        Console.WriteLine(new RgbaPixel(100, 100, 100, 1f));


        Console.WriteLine("  ЗАДАНИЕ 2: ПАТТЕРН НАБЛЮДАТЕЛЬ");

        NewsPublisher publisher = new NewsPublisher();

        EmailSubscriber email = new EmailSubscriber("user@mail.ru");
        SmsSubscriber sms = new SmsSubscriber("+7-900-123-45-67");
        PushSubscriber push1 = new PushSubscriber("Телефон Ивана");
        PushSubscriber push2 = new PushSubscriber("Планшет Марины");

        publisher.Subscribe(email);
        publisher.Subscribe(sms);
        publisher.Subscribe(push1);
        publisher.Subscribe(push2);

        publisher.PublishArticle("Учёные открыли новую планету!");
        publisher.PublishArticle("Вышел новый смартфон!");

        Console.WriteLine();
        publisher.Unsubscribe(sms);
        publisher.PublishArticle("Эту новость SMS не получит");

        Console.WriteLine("  ЗАДАНИЕ 3: ДЕРЕВО");

        TreeNode root = new TreeNode("Корень");
        TreeNode branch1 = new TreeNode("Ветка 1");
        TreeNode branch2 = new TreeNode("Ветка 2");
        TreeNode leaf1 = new TreeNode("Лист 1");
        TreeNode leaf2 = new TreeNode("Лист 2");
        TreeNode branch3 = new TreeNode("Ветка 3");
        TreeNode leaf3 = new TreeNode("Лист 3");
        TreeNode leaf4 = new TreeNode("Лист 4");

        branch1.AddChild(leaf1);
        branch1.AddChild(leaf2);
        branch3.AddChild(leaf3);
        branch3.AddChild(leaf4);
        branch2.AddChild(branch3);
        root.AddChild(branch1);
        root.AddChild(branch2);

        Console.WriteLine("Всё дерево:");
        root.PrintAll();

        Console.WriteLine("\nПоддерево начиная с Ветки 2:");
        branch2.PrintAll();
    }
}
