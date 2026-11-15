import java.util.Scanner;

public class tekboyutkarakter {
    public static void main(String[] args) {
        Scanner a = new Scanner(System.in);
        System.out.print("Bir Kelime Giriniz: ");
        String kelime = a.next();
        System.out.println("Girdiğiniz Kelimenin uzunluğu: " + kelime.length());// case harf olay mansına gelir
        System.out.println("Kelimenin küçültülmüş: " + kelime.toLowerCase());// küçükyazar
        System.out.println("Kelimenin Büyütülmüş hali: " + kelime.toUpperCase());// Büyük Yazar
        System.out.println("a harfinin bulunduğu sıra: " + kelime.indexOf("a"));
        System.out.println("Kelimenin 5 ile 10. harfler arası: " + kelime.substring(0, 6));//Başlangıç alır Bitiş indeksi-1

        a.close();
    }
}
