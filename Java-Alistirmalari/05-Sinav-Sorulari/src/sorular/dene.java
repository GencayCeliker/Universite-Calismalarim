package sorular;
import java.util.*;
public class dene {

	public static void main(String[] args) {
		Random rg=new Random();
		Scanner giris=new Scanner(System.in);
		int N,S;
		String devam="E";
		while(devam=="E") {
			N=0;
			S=rg.nextInt(1,10);
			while(N!=S) {
				System.out.println("Bir Sayı giriniz :");
				N=giris.nextInt();
				if(N<S)System.out.println("Ggirdiginiz Sayı kucuk");
				else if(N>S)System.out.println("Girdiniz Sayı buyuk");
				else {
					System.out.println("bravo kazandın");
					System.out.println("Tekraraoynamak istiyomu");
					devam=giris.next();
				}
			}if(devam=="H")break;
		}
	}

}
