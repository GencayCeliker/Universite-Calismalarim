package odev;
import java.util.*;
public class bssoru {
    public static void main(String[] args) {
        //Y=axkare+bx+c şeklindeki ikinci dereceden bir bilinmeyenli tüm köklerini hesaplayıp ekrana yazdıran akış+java 
        //Not:delta>0 2reel kök var delta<0 2 komplex kök var
        Scanner al = new Scanner(System.in);
       
        System.out.print("a katsayısını giriniz: ");
        double a = al.nextDouble();
        System.out.print("b katsayısını giriniz: ");
        double b = al.nextDouble();
        System.out.print("c katsayısını giriniz: ");
        double c = al.nextDouble();
        double delta = b * b - 4 * a * c;

        if (delta > 0) {
            // İki reel kök var
            double x1 = (-b + Math.sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.sqrt(delta)) / (2 * a);
            System.out.println("İki reel kök var: x1 = " + x1 + ", x2 = " + x2);
        } else if (delta == 0) {
            // Bir reel kök var
            double x = -b / (2 * a);
            System.out.println("Bir reel kök var: x = " + x);
        } else {
            // İki kompleks kök var
            double real = -b / (2 * a);
            double reald = Math.sqrt(-delta) / (2 * a);
            System.out.printf("İki kompleks kök var: x1 = %.2f + %.2fi, x2 = %.2f - %.2fi%n", real, reald, real,reald);
        }

        al.close();


    }
}


