Console.WriteLine("---Checkout---");
Console.WriteLine("Pilih Metode:");
Console.WriteLine("1. Bank Transfer");
Console.WriteLine("2. E-Wallet");
Console.WriteLine("3. Kartu Kredit");
Console.Write("Masukkan pilihan Anda: ");
string pilihan = Console.ReadLine();

switch (pilihan)
{
    case "1":
        BankTransfer tf = new BankTransfer();
        tf.Bayar(100000);
        break;
    case "2":
        EWallet ewallet = new EWallet();
        ewallet.Bayar(100000);
        break;
    case "3":
        KartuKredit kredit = new KartuKredit();
        kredit.Bayar(100000);
        break;
    default:
        Console.WriteLine("Pilihan tidak valid");
        break;
}

class MetodePembayaran
{
    public virtual void Bayar(int jumlah)
    {
        Console.WriteLine("Segera lakukan pembayaran!");
    }
}

class BankTransfer : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Silahkan transfer sejumlah Rp{jumlah.ToString("N0")} ke nomer rekening saya");
    }
}

class EWallet : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Saldo terpotong sejumlah Rp{jumlah.ToString("N0")}");
    }
}

class KartuKredit : MetodePembayaran
{
    public override void Bayar(int jumlah)
    {
        Console.WriteLine($"Transaksi sejumlah Rp{jumlah.ToString("N0")} berhasil dilakukan");
    }
}
