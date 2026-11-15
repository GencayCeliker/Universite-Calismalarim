package odev;
import java.util.Scanner;
public class soru3 {

	public static void main(String[] args) {
		Scanner giris=new Scanner(System.in);
		System.out.print("1. sayıyı giriniz:");
		int n=giris.nextInt();
		int top=0,art=0;
		
		for(int s=1; s<=19; s++) {
			top=n+n+n+n+n+n+n+n+n+n+n+n+n+n+n+n+n+n+n+n; //20 tane n i topla
			System.out.print(s+1+" .sayıyı giriniz:");
			n=giris.nextInt();
			
		}
		art=top/20;
		System.out.println("sayıların aritmatik ort: "+art+"\nsayıların toplamı: "+top);

	}

}
