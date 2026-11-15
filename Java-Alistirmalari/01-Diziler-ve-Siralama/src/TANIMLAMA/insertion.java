package TANIMLAMA;

public class insertion {

	public static void main(String[] args) {
		int S;
		int[] A= {10,60,1,8,58,11,9,45,61,66};
		int n=A.length;
		for(int i=0 ; i<=n-2 ; i++)
			for(int j=i+1; j<=n-1;j++)
				if(A[i]>A[j]) {
					S=A[j];
					A[j]=A[i];
					A[i]=S;
				}
		for(int i=0; i<=n-1; i++)
			System.out.println(A[i]);

	}

}
