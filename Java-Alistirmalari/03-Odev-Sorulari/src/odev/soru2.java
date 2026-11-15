package odev;
import java.util.Scanner;
public class soru2 {

	public static void main(String[] args) {
		Scanner giris=new Scanner(System.in);
		System.out.print("1. sayıyı giriniz:");
		int n=giris.nextInt();//veri girisi isteme
		int k=0;
		
		for(int s=1; s<=19;s++ ) {
			System.out.print(s+1+" .sayıyı giriniz:");
			n=giris.nextInt();
			
			if(n<=30) {
				k=k+1;
				
			}
		}
		System.out.println(k+1+" tane vardır.");


	}

}
