using System;

Nokia nokia = new Nokia("99999-1111", "Nokia X", "123456789", 64);
Iphone iphone = new Iphone("99999-2222", "iPhone 15", "987654321", 128);

Console.WriteLine("=== NOKIA ===");
nokia.Ligar();
nokia.ReceberLigacao();
nokia.InstalarAplicativo("WhatsApp");

Console.WriteLine();

Console.WriteLine("=== IPHONE ===");
iphone.Ligar();
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Instagram");
