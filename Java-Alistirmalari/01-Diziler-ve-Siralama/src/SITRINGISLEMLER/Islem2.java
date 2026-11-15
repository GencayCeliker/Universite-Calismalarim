package SITRINGISLEMLER;
import java.util.Scanner;
public class Islem2 {
	public static void main(String[] args) {
		//Scanner oku=new Scanner(System.in);
		//char ch='a';
		// acaba a karakterinin ACII kodu nedir?
		//int asciikod=ch;
		//System.out.print("a: "+asciikod); 
		//int castascii=(int)ch;
		//System.out.print("a: "+castascii);
		//System.out.println();
		//System.out.println("0-255 aralığında bir rakam giriniz: ");
		//int rakam=oku.nextInt();
		//System.out.println("Girdiğiniz rakamın ASCII karakteri: "+(char) rakam);
		
		/*UYGULAMA*/
		// Klavyeden girilen bir cümlenin her bir karakterini tek tek alıp büyütüp yukarıdan aşağı 
		//ekrana yazdıran java kodunu tasarayınız.
		Scanner oku=new Scanner(System.in);
		System.out.println("bir cümle giriniz: ");
		String cumle=oku.next();
		for(int i=0; i<cumle.length();i++) {
			String hf=cumle.substring(i,i+1).toUpperCase();
			System.out.println(hf);
		}
		
		
		
	}

}
