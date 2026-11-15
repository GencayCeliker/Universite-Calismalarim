package DIZILER;

public class TerCevir {

	public static void main(String[] args) {
		int [] dizi= {3,15,9,45,90,1};
		//dizi'={1,90,45,9,15,3} sonuç bu olcak
		int [] tersdizi=new int[dizi.length];
		for(int i=0; i<=(dizi.length/2)-1;i++) {
			int swap=dizi[i];
			dizi[i]=dizi[dizi.length-1-i];
			dizi[dizi.length-1-i]=swap;
		}
		for(int i=0; i<=(dizi.length-1);i++) {
			System.out.print(dizi[i]+",");
		}
	}
}