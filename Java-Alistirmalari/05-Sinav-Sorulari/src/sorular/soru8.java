package sorular;
import java.util.*;
public class soru8 {

	public static void main(String[] args) {
		int TEK=0,TTOP=0,CIFT=0,CTOP=0,K;
		
		Scanner Z=new Scanner(System.in);
		
		
		for(int N=1; N<=10; N++) {
			System.out.print(N+". Sayı giriniz:"); 
			K=Z.nextInt();
			
			if(K%2==0) {
				CIFT++;
				CTOP=CTOP+K;
			 }
		else {
				TEK++;
				TTOP=TTOP+K;
			 }
		}
		System.out.println("Tek Sayı Adeti: "+TEK); 
		System.out.println("Tek Sayı Toplamları: "+TTOP); 
		System.out.println(); 
		System.out.println("CİFT Sayı Adeti: "+CIFT); 
		System.out.println("CİFT Sayı Toplamları: "+CTOP); 

	}

}
