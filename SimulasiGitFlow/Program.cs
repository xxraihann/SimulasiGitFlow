using System;

class Program
{
    static void Main()
    {
        // Mendeklarasikan variabel username dan password yang valid
        string validUsername = "admin";
        string validPassword = "1234";

        // Input dari pengguna
        Console.Write("Masukkan username: ");
        string username = Console.ReadLine();

        Console.Write("Masukkan password: ");
        string password = Console.ReadLine();

        // Mengecek apakah username dan password cocok
        if (username == validUsername && password == validPassword)
        {
            Console.WriteLine("Login berhasil! Selamat datang, " + username + ".");
        }
        else
        {
            Console.WriteLine("Login gagal! Username atau password salah.");
        }

        // Menunggu input untuk menutup program
        Console.ReadLine();
    }
}