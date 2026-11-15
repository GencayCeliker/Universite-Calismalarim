package DIZILER;
import java.util.*;
public class faktoriyel {

	public static void main(String[] args) {
		// Klavyeden girilen 0 ile 15 arasındaki sayıların faktöryelini hesaplayıp
		//ekrana yazdıran alt programlı akış diagramını tasarlayınız+java
		
		int n=-1;
		Scanner oku=new Scanner(System.in);
		
		while(n>25||n<0) {
			System.out.println("0 ile 15 arasında Bir Sayı giriniz: ");
			 n=oku.nextInt();
		}
		long sonuc=faktoriyel(n);
		System.out.print(n+"!= "+faktoriyel(n));
	}
	public static long faktoriyel(int sayi) {
		int fakt=1;
		if(sayi==0)return 1;
		else {
			
			for(int a=1;a<=sayi;a++)
				fakt=fakt*a;
			return fakt;
			
		}
	}
}
