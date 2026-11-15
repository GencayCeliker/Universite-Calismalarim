package TANIMLAMA;
public class buble_method {
	public static void main(String[] args) {
		yaz("BUGÜN KADINLARIMIZI OKULUMUZDA AĞIRLADIK S");
		System.out.print(topla(5.5,7.8));
		
	}
	static double topla(double sayi1,double sayi2) {
		return sayi1+sayi2;
	}
	
	public static void yaz(String mesaj) {
		System.out.print(mesaj);
	}

}
