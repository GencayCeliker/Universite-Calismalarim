package odevler;

public class mukemmelsayilar {

	public static void main(String[] args) {
		//mükemmel sayı
		
		for(int i=2; i<=6;i++) {
			
			int toplam=0;
			for(int k=1; k<=i;k++) {
				if(i%k==0) {
					toplam +=k;
				//System.out.print(" ");
				System.out.print(k +"+");
				}
			}
			if(i*2==toplam) {	
				System.out.println(" sayı mükemmel sayıdır: " + i);
			}
			else  System.out.println(" sayı mükemmel sayı değildir: " + i);
			//System.out.println(" ");
			System.out.println(" sonuc "+toplam);
			System.out.println(i+". sayı");
			
		}
	}
}
