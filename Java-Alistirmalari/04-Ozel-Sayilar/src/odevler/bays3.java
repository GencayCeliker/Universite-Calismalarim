package odevler;
import java.util.*;
public class bays3 {

	public static void main(String[] args) {
		Scanner K=new Scanner(System.in);
		System.out.println("sayi gir");
		int sayi=K.nextInt();
		
		if(sayi>0 && sayi<999999 ) {
			int birler=(sayi/1)%10;
			int onlar=(sayi/10)%10;
			int yuzler=(sayi/100)%10;
			int binler=(sayi/1000)%10;
			int onbinler=(sayi/10000)%10;
			int yuzbinler=(sayi/100000)%10;
			
			
			System.out.println("Basamaklar: "+
			"\n"+"1 ler basamağı: "+birler+","+
			"\n"+"10 ler basamağı: "+onlar+","+
			"\n"+"100 ler basamağı: "+yuzler+","+
			"\n"+"1000 ler basamağı: "+binler+","+
			"\n"+"10000 ler basamağı: "+onbinler+","+
			"\n"+"100000 ler basamağı: "+yuzbinler+",");
		}
		else System.out.println("Hatalı giriş tekrara dene");
	}
}
