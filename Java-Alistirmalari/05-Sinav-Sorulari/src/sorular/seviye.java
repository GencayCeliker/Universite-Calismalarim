package sorular;
import java.util.*;
public class seviye {

	public static void main(String[] args) throws InterruptedException {
/*
        Scanner scanner = new Scanner(System.in);
        System.out.print("Bir cümle giriniz: ");
        String cumle = scanner.nextLine();

        String[] kelimeler = cumle.split(" ");
        int maxUzunluk = 0;

        for (String kelime : kelimeler) {
            if (kelime.length() > maxUzunluk) {
                maxUzunluk = kelime.length();
            }
        }

        for (int i = 0; i < maxUzunluk; i++) {
            for (String kelime : kelimeler) {
                if (i < kelime.length()) {
                    System.out.print(kelime.charAt(i) + " ");
                } else {
                    System.out.print("  ");
                }
            }
            System.out.println();
        }
    
*/

/*

//sayı mı string ifademi

Scanner scanner = new Scanner(System.in);
System.out.print("Bir kelime giriniz: ");
String giris = scanner.nextLine();

if (giris.matches("[-+]?\\d+(\\.\\d+)?")) {
    System.out.println("Girdiğiniz ifade bir sayı.");
} else {
    System.out.println("Girdiğiniz ifade bir string.");
}

scanner.close();
*/






Scanner scanner = new Scanner(System.in);
System.out.print("Cümleyi giriniz: ");
String metin = scanner.nextLine();
int genislik = 10; // Bant genişliği

// Metne boşluk ekleyerek kayan yazı efekti oluşturma
metin = metin + "          "; // 10 boşluk ekleyerek döngüyü tamamlar

while (true) { // Sonsuz döngü
    for (int i = 0; i <= metin.length() - genislik; i++) {
        System.out.printf("\033[H\033[2J"); // Konsolu temizler
        System.out.flush();
        System.out.println(metin.substring(i, i + genislik));
        Thread.sleep(200); // 200 milisaniye bekle
    }
}




/*
Scanner scanner = new Scanner(System.in);
System.out.print("Kelimeyi giriniz: ");
String metin = scanner.nextLine();

int width = 30; // Konsol genişliği
int height = 10; // Konsol yüksekliği

while (true) {
    // Soldan sağa
    for (int i = 0; i <= width - metin.length(); i++) {
        System.out.print("\033[H\033[2J");
        System.out.flush();
        System.out.println(" ".repeat(i) + metin);
        Thread.sleep(100);
    }

    // Yukarıdan aşağıya
    for (int i = 0; i <= height - 1; i++) {
        System.out.print("\033[H\033[2J");
        System.out.flush();
        System.out.println("\n".repeat(i) + metin);
        Thread.sleep(100);
    }

    // Sağdan sola
    for (int i = width - metin.length(); i >= 0; i--) {
        System.out.print("\033[H\033[2J");
        System.out.flush();
        System.out.println(" ".repeat(i) + metin);
        Thread.sleep(100);
    }

    // Aşağıdan yukarıya
    for (int i = height - 1; i >= 0; i--) {
        System.out.print("\033[H\033[2J");
        System.out.flush();
        System.out.println("\n".repeat(i) + metin);
        Thread.sleep(100);
    }
  */  
}


}
