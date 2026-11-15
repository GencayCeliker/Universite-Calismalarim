import java.util.Scanner;
public class tekboyutkarakter2 {
    public static void main(String[] args) {
        //#48-#57arası ASCII
        //0123456789
        //#65
        Scanner oku=new Scanner(System.in);
        char ch='a';//Tek karakterlik string tipi
        int ascii=ch;
        int castascii=(int) ch;
        System.out.println(ch+" Karakterinin ACII değeri:"+ascii);
        System.out.println(ch+" Karakterinin ACII değeri:"+castascii);
        //uygulama sorusu Klavyeden girilen bir kelimeyi harh harf büyüten ve ekrana yazdıran ekrana yazdıran
        oku.close();
    }
}
