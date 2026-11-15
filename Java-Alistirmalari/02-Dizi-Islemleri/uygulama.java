import java.util.Scanner;

public class uygulama {
    public static void main(String[] args) {
        // uygulama sorusu Klavyeden girilen bir kelimeyi harf harf büyüten ve ekrana
        // yazdıran
        Scanner oku = new Scanner(System.in);
        System.out.println("Lütfen Bir Kelime Giriniz");
        String kelime = oku.next();
        for (int i = 0; i < kelime.length(); i++) {
            String harf = kelime.substring(i, i + 1).toUpperCase();// Substring
            System.out.print(harf);
        }
        oku.close();
    }
}
