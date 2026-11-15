package odev;
import java.util.Scanner;
public class soru4 { // 20 sayının karelerini ve kareköklerini bul

	public static void main(String[] args) {
		//Scanner giris=new Scanner(System.in);
		//System.out.print("1. sayıyı giriniz:");
		//int n=giris.nextInt();
		float k=0,kk=0;
		
		for(int s=1; s<=3; s++) {
			Scanner giris=new Scanner(System.in);
			System.out.print(s+".sayıyı giriniz:");
			float n=giris.nextInt();
			
			k=n*n;
			kk=n/2;
			System.out.println(s+". sayının karesi: "+k+" karekökü: "+kk);
		}
	}

}
