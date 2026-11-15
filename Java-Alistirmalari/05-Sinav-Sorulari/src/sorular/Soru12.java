package sorular;
import java.util.*;
public class Soru12 {
	
	public static void main(String[] args) {
		Scanner z=new Scanner(System.in);
		int N=0;
		while(N<3) {
			System.out.print("Lütfen 1 den büyük bir sayi giriniz:");
			N=z.nextInt();
		}
		int S=0;
		for(int D=2; D<=N-1; D++) if(N % D == 0) S++;
		if(S>0) System.out.println("Girdiğiniz Sayı asal değildir.");
		else System.out.println("Girdiğiniz sayı asaldır.");


	}

}
