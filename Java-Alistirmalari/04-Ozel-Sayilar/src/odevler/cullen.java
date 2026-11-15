package odevler;

public class cullen {

	public static void main(String[] args) {

		for(int i=1; i<=20;i++) {
			int cul=(int) (Math.pow(2, i)*i+1);
			int S=0;
			for(int j=2; j<=cul-1; j++) if(cul % j == 0) S++;
			if(S>0) System.out.println(cul+" cullen.");
			else System.out.println(cul+" asal cullen.");
		}
	}
}
