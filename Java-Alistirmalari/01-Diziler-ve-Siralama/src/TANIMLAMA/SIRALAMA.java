package TANIMLAMA;

public class SIRALAMA {

	public static void main(String[] args) {
		int c;
		int [] PUAN= {85,90,67,92,16,8,46,76,35,23};
		
		for(int i=0; i<=8; i++) for(int j=i+1;j<=9;j++) {
			if(PUAN[i]>PUAN[j]) {
				c=PUAN[i];
				PUAN[i]=PUAN[j];
				PUAN[j]=c;
			}
		}
		for(int i=0; i<=9; i++)System.out.println(PUAN[i]);
		

	}

}
