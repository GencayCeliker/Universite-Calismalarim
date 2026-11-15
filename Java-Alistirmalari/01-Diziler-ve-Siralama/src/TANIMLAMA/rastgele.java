package TANIMLAMA;
import java.util.Random;
public class rastgele {

	public static void main(String[] args) {
		int c;
		Random rs=new Random();
		int [] dizi=new int [1000];
		for(int i=0; i<=999; i++) dizi[i]=rs.nextInt(0,10000);
		for(int i=0; i<=998; i++) {
			for(int j=i+1; j<=999; j++ ) {
				if(dizi[i]>dizi[j]) {
					c=dizi[i];
					dizi[i]=dizi[j];
					dizi[j]=c;
				}
			}
		}
		for(int i=0; i<999; i++) System.out.println(dizi[i]);
	}
}	
