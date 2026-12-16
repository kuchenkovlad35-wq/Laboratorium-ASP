namespace BookStore.Web.Middleware;

// singleton - bezpieczny wielowątkowo licznik
public class RequestStats
{
    private long _total;

    // odczyt stanu licznika
    public long Total => Interlocked.Read(ref _total);

    // inkrementacja licznika
    public long Hit() => Interlocked.Increment(ref _total);
}
