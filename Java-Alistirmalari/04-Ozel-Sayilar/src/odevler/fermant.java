package odevler;

public class fermant {

	public static void main(String[] args) {
	for(int i=0; i<=4;i++) {
			int fer =(int)Math.pow(2, Math.pow(2, i)) + 1;
			System.out.println(fer+" fermant sayı");
		}
	//fermat	
	
   /* for (int n = 0; n < 6; n++) {
        long fermat= (long)Math.pow(2, Math.pow(2, n)) + 1;
        System.out.println("Fermat Sayısı: " + n + ": " + fermat);

    	}*/
	}
}
