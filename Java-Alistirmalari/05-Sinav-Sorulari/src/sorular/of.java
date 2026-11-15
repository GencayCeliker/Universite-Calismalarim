package sorular;
import java.util.*;
public class of {

	public static void main(String[] args) {
		// -Klavyeden rastgele girilen 100 adet pozitif sayının en büyüğü, en küçüğü, toplamı ve ortalamasını ekrana yazdıran JAVA Kodunu tasarlayınız.
			
		Scanner giris=new Scanner(System.in);
		int N=0;
		while(N<1) {
			System.out.print("Lütfen 0 dan büyük sayı giriniz: ");
			N=giris.nextInt();
		}
		float EB=N,EK=N,ORT=0,TOP=N;
		N=0;
		for(int K=2; K<=5;K++) {
			while(N<1) {
				System.out.println("0 dan buyuk sayıgir:");
				N=giris.nextInt();
			}
			if(EB<N) EB=N;
			else if(EK<N) EK=N;
			TOP+=N;
			ORT=TOP/K;
			N=0;
		}
		System.out.println("enbuyuk:"+EB);
		System.out.println("enkucuk:"+EK);
		System.out.println("toplamı:"+TOP);
		System.out.println("ortalama:"+ORT);
	}

}
