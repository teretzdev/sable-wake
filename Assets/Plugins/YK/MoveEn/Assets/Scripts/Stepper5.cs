namespace moveen.core {
    using System;
    using System.Collections.Generic;
    using moveen.descs;
    using moveen.utils;
    using UnityEngine;

    [Serializable] public class Stepper5 : Tickable {

        [Tooltip("Logical right leg to calculate gait (even for multipeds)")] public int leadingLegRight;
        [Tooltip("Logical left leg to calculate gait (even for multipeds)")] public int leadingLegLeft = 1;
        [Range(0,1)][Tooltip("Step phase. 0.5 - normal step. 0.1 - left right pause. 0.9 - right left pause")] public float phase = 0.5f;
        [Range(0,1)][Tooltip("The leg will try to get more support from behind")] public float lackOfSpeedCompensation = 0.1f;
        public float rewardSelf = 2;
        public float rewardOthers = 2;
        public float affectOthers;
        public float rewardPare = 5;
        public float affectCounter = 20;
        [HideInInspector] public float runJumpTime;
        public bool forceBipedalEarlyStep;
        [Tooltip("Reduce foot entanglement for bipedals")] public bool bipedalForbidPlacement;
        [Tooltip("Protects the body from fall through. Must be enabled if no colliders is used")] public bool protectBodyFromFallthrough = true;
        [Tooltip("Ceiling height which will not be seen as a floor, through which it fell. Don't make it too small, as it is critical on steep slopes")] public float protectBodyFromFallthroughMaxHeight = 1;
        [Header("Body movement")][Range(0.5f,1.5f)][Tooltip("0.5 - lower body between lands, 1 - no lowering, 1.5 - higher between lands (unnatural)")] public float downOnStep = 0.7f;
        public MotorBean horizontalMotor;
        public MotorBean verticalMotor;
        public MotorBean rotationMotor;
        [Header("Center Of Gravity simulation (important for certain gait)")][Tooltip("Center Of Gravity")] public float cogUpDown;
        [Range(-0.5f,0.5f)][Tooltip("Rotate around Center Of Gravity")] public float cogAngle = 0.2f;
        public float cogRotationMultiplier = 1;
        [Tooltip("Push acceleration to compensate Center Of Gravity")] public float cogAccel = 10;
        [Header("Body helps or opposes legs position")][Range(-1,1)][Tooltip("Rotation for the body to help steps length or oppose (-1 - clumsy, +1 - agile)")] public float bodyLenHelp;
        [Tooltip("Body helps the length in movement only")] public bool bodyLenHelpAtSpeedOnly = true;
        [Tooltip("Speed at which maximum rotation is achieved")] public float bodyLenHelpMaxSpeed = 1;
        [Header("Hip")][Range(0,0.5f)][Tooltip("Hip flexibility relative to the body")] public float hipFlexibility;
        [HideInInspector] public Quaternion wantedHipRot;
        Quaternion slowLocalHipRot;
        [Tooltip("Hip position relative to the body (center of its rotation)")] public Vector3 hipPosRel = new Vector3(0, -0.5f, 0);
        [HideInInspector] public Vector3 hipPosAbs;
        [HideInInspector] public Quaternion hipRotAbs = Quaternion.identity;
        [NonSerialized] public bool doTickHip;
        [Header("_system")] public bool collectSteppingHistory;
        public bool showPhaseDials;
        [HideInInspector] public Quaternion projectedRot;
        [HideInInspector] public Vector3 realSpeed;
        [HideInInspector] public Vector3 g = new Vector3(0, -9.81f, 0);
        [HideInInspector] public Vector3 realBodyAngularSpeed;
        [HideInInspector][InstrumentalInfo] public Vector3 resultAcceleration;
        [HideInInspector][InstrumentalInfo] public Vector3 resultRotAcceleration;
        [HideInInspector] public Vector3 realBodyPos;
        [HideInInspector] public Quaternion realBodyRot = Quaternion.identity;
        [HideInInspector] public Vector3 projPos;
        [HideInInspector][InstrumentalInfo] public Vector3 inputWantedPos;
        [HideInInspector] public Quaternion inputWantedRot;
        [HideInInspector][InstrumentalInfo] public Vector3 inputAnimPos;
        [HideInInspector] public Quaternion inputAnimRot;
        [NonSerialized] public ISurfaceDetector surfaceDetector = new SurfaceDetectorStub();
        [NonSerialized] public List<MoveenSkelBase> legSkel = MUtil2.al<MoveenSkelBase>();
        [NonSerialized] public List<Step2> steps = MUtil2.al<Step2>();
        [NonSerialized] public Vector3 up = new Vector3(0, 1, 0);
        [HideInInspector][InstrumentalInfo] public Vector3 imCenter;
        [HideInInspector][InstrumentalInfo] public Vector3 imCenterSpeed;
        [HideInInspector][InstrumentalInfo] public Vector3 imCenterAngularSpeed;
        [HideInInspector][InstrumentalInfo] public Vector3 imBody;
        [HideInInspector][InstrumentalInfo] public Vector3 imBodySpeed;
        [HideInInspector][InstrumentalInfo] public Vector3 imActualCenterSpeed;
        [HideInInspector][InstrumentalInfo] public Vector3 speedLack;
        [HideInInspector][InstrumentalInfo] public Vector3 virtualForLegs;
        [HideInInspector][InstrumentalInfo] public float midLen;

        public Stepper5() {
            MUtil.logEvent(this, "constructor");
        }
        public virtual void setWantedPos(float dt, Vector3 wantedPos, Quaternion wantedRot) {
            inputWantedPos = wantedPos;
            inputWantedRot = wantedRot;
            projPos = project(realBodyPos);
            projectedRot = MUtil.qToAxes(wantedRot.rotate(new Vector3(1, 0, 0)).getXForVerticalAxis(up), up);
        }
        public virtual void tick(float dt) {
            for (int i = 0; (i < steps.Count); (i)++)  {
                if ((steps[i].thisTransform == null))  {
                    legSkel.RemoveAt(i);
                    steps.RemoveAt(i);
                    (i)--;
                }
            }
            for (int i = 0; (i < steps.Count); (i)++)  {
                Step2 step = steps[i];
                step.collectSteppingHistory = collectSteppingHistory;
                if (collectSteppingHistory)  {
                    step.paramHistory.next();
                }
            }
            tickHip(dt);
            calcAbs(dt);
            Step2 right = (((leadingLegRight < steps.Count)) ? (steps[leadingLegRight]) : (null));
            Step2 left = (((leadingLegLeft < steps.Count)) ? (steps[leadingLegLeft]) : (null));
            if (((right != null) && (left != null)))  {
                float p0 = right.timedProgress;
                float p1 = left.timedProgress;
                float fr = MyMath.fract((p1 - p0));
                if ((fr > phase))  {
                    right.beFaster = 0.5f;
                    left.beFaster = 0;
                } else  {
                    if ((fr < phase))  {
                        right.beFaster = 0;
                        left.beFaster = 0.5f;
                    }
                }
                right.legSpeed *= (1 + right.beFaster);
                left.legSpeed *= (1 + left.beFaster);
            }
            tickSteps(dt);
        }
/*GENERATED*/        [Optimize]
/*GENERATED*/        void tickHip(float dt) {
/*GENERATED*/            Step2 right = (((leadingLegRight < steps.Count)) ? (steps[leadingLegRight]) : (null));
/*GENERATED*/            Step2 left = (((leadingLegLeft < steps.Count)) ? (steps[leadingLegLeft]) : (null));
/*GENERATED*/            if (((left != null) && (right != null)))  {
/*GENERATED*/                midLen = ((left.maxLen + right.maxLen) / 2);
/*GENERATED*/            }
/*GENERATED*/            wantedHipRot = projectedRot;
/*GENERATED*/            int dockedCount = 0;
/*GENERATED*/            int airCount = 0;
/*GENERATED*/            for (int i = 0; (i < steps.Count); i = (i + 1))  {
/*GENERATED*/                if (steps[i].dockedState)  {
/*GENERATED*/                    dockedCount = (dockedCount + 1);
/*GENERATED*/                } else  {
/*GENERATED*/                    airCount = (airCount + 1);
/*GENERATED*/                }
/*GENERATED*/            }
/*GENERATED*/            for (int i = 0; (i < steps.Count); i = (i + 1))  {
/*GENERATED*/                steps[i].canGoAir = (dockedCount == 0);
/*GENERATED*/            }
/*GENERATED*/            float i_58 = (realBodyRot.x * 2);
/*GENERATED*/            float i_60 = (realBodyRot.z * 2);
/*GENERATED*/            float i_56 = (((realBodyRot.x * (realBodyRot.y * 2)) - (realBodyRot.w * i_60)) * cogUpDown);
/*GENERATED*/            float i_61 = ((1 - ((realBodyRot.x * i_58) + (realBodyRot.z * i_60))) * cogUpDown);
/*GENERATED*/            float i_72 = (((realBodyRot.y * i_60) + (realBodyRot.w * i_58)) * cogUpDown);
/*GENERATED*/            float i_319 = 0;
/*GENERATED*/            float i_320 = 0;
/*GENERATED*/            float i_321 = 0;
/*GENERATED*/            Quaternion wantedRot = inputWantedRot;
/*GENERATED*/            for (int i = 0; (i < steps.Count); i = (i + 1))  {
/*GENERATED*/                Step2 step = steps[i];
/*GENERATED*/                if ((!step.dockedState && !step.wasTooLong))  {
/*GENERATED*/                    Vector3 i_57 = step.comfortPosRel;
/*GENERATED*/                    float i_172 = i_57.x;
/*GENERATED*/                    float i_173 = i_57.y;
/*GENERATED*/                    float i_174 = i_57.z;
/*GENERATED*/                    Vector3 rollAxis = new Vector3(
/*GENERATED*/                        ((i_173 * up.z) - (i_174 * up.y)), 
/*GENERATED*/                        ((i_174 * up.x) - (i_172 * up.z)), 
/*GENERATED*/                        ((i_172 * up.y) - (i_173 * up.x)));
/*GENERATED*/                    Quaternion rollQuaternion = Quaternion.AngleAxis((float)(((cogAngle / Math.PI) * 180)), rollAxis);
/*GENERATED*/                    float i_175 = -i_56;
/*GENERATED*/                    float i_176 = -i_61;
/*GENERATED*/                    float i_178 = -i_72;
/*GENERATED*/                    float i_181 = rollQuaternion.x;
/*GENERATED*/                    float i_182 = rollQuaternion.y;
/*GENERATED*/                    float i_183 = rollQuaternion.z;
/*GENERATED*/                    float i_184 = rollQuaternion.w;
/*GENERATED*/                    float i_116 = (i_181 * 2);
/*GENERATED*/                    float i_117 = (i_182 * 2);
/*GENERATED*/                    float i_118 = (i_183 * 2);
/*GENERATED*/                    float i_121 = (i_182 * i_117);
/*GENERATED*/                    float i_124 = (i_181 * i_118);
/*GENERATED*/                    float i_127 = (i_184 * i_117);
/*GENERATED*/                    float i_87 = (
/*GENERATED*/                        (
/*GENERATED*/                        ((1 - (i_121 + (i_183 * i_118))) * i_175) + 
/*GENERATED*/                        (((i_181 * i_117) - (i_184 * i_118)) * i_176) + 
/*GENERATED*/                        ((i_124 + i_127) * i_178)) + 
/*GENERATED*/                        i_56);
/*GENERATED*/                    float i_89 = (
/*GENERATED*/                        (
/*GENERATED*/                        ((i_124 - i_127) * i_175) + 
/*GENERATED*/                        (((i_182 * i_118) + (i_184 * i_116)) * i_176) + 
/*GENERATED*/                        ((1 - ((i_181 * i_116) + i_121)) * i_178)) + 
/*GENERATED*/                        i_72);
/*GENERATED*/                    float i_135 = (realBodyRot.x * 2);
/*GENERATED*/                    float i_139 = (realBodyRot.y * 2);
/*GENERATED*/                    float i_141 = (realBodyRot.z * 2);
/*GENERATED*/                    float i_143 = (realBodyRot.y * i_139);
/*GENERATED*/                    float i_164 = (realBodyRot.x * i_141);
/*GENERATED*/                    float i_169 = (realBodyRot.w * i_139);
/*GENERATED*/                    i_319 = (
/*GENERATED*/                        i_319 + 
/*GENERATED*/                        ((((1 - (i_143 + (realBodyRot.z * i_141))) * i_87) + ((i_164 + i_169) * i_89)) * cogAccel));
/*GENERATED*/                    i_320 = (
/*GENERATED*/                        i_320 + 
/*GENERATED*/                        (
/*GENERATED*/                        (
/*GENERATED*/                        (((realBodyRot.x * i_139) + (realBodyRot.w * i_141)) * i_87) + 
/*GENERATED*/                        (((realBodyRot.y * i_141) - (realBodyRot.w * i_135)) * i_89)) * 
/*GENERATED*/                        cogAccel));
/*GENERATED*/                    i_321 = (
/*GENERATED*/                        i_321 + 
/*GENERATED*/                        ((((i_164 - i_169) * i_87) + ((1 - ((realBodyRot.x * i_135) + i_143)) * i_89)) * cogAccel));
/*GENERATED*/                    if ((cogRotationMultiplier != 1))  {
/*GENERATED*/                        rollQuaternion = Quaternion.AngleAxis((float)((((cogAngle * cogRotationMultiplier) / Math.PI) * 180)), rollAxis);
/*GENERATED*/                    }
/*GENERATED*/                    float i_105 = wantedRot.x;
/*GENERATED*/                    float i_106 = wantedRot.y;
/*GENERATED*/                    float i_107 = wantedRot.z;
/*GENERATED*/                    float i_108 = wantedRot.w;
/*GENERATED*/                    float i_109 = rollQuaternion.x;
/*GENERATED*/                    float i_110 = rollQuaternion.y;
/*GENERATED*/                    float i_111 = rollQuaternion.z;
/*GENERATED*/                    float i_112 = rollQuaternion.w;
/*GENERATED*/                    wantedRot = new Quaternion(
/*GENERATED*/                        (((i_108 * i_109) + (i_105 * i_112) + (i_106 * i_111)) - (i_107 * i_110)), 
/*GENERATED*/                        (((i_108 * i_110) + (i_106 * i_112) + (i_107 * i_109)) - (i_105 * i_111)), 
/*GENERATED*/                        (((i_108 * i_111) + (i_107 * i_112) + (i_105 * i_110)) - (i_106 * i_109)), 
/*GENERATED*/                        ((((i_108 * i_112) - (i_105 * i_109)) - (i_106 * i_110)) - (i_107 * i_111)));
/*GENERATED*/                }
/*GENERATED*/            }
/*GENERATED*/            if ((((bodyLenHelp != 0) && (left != null)) && (right != null)))  {
/*GENERATED*/                Vector3 i_113 = right.posAbs;
/*GENERATED*/                Vector3 i_114 = left.posAbs;
/*GENERATED*/                float i_138 = (i_113.x - i_114.x);
/*GENERATED*/                float i_140 = (i_113.z - i_114.z);
/*GENERATED*/                float i_88 = 0;
/*GENERATED*/                float i_91 = 0;
/*GENERATED*/                float i_92 = 0;
/*GENERATED*/                float i_216 = (float)(Math.Sqrt(((i_138 * i_138) + (i_140 * i_140))));
/*GENERATED*/                if ((i_216 > Vector3.kEpsilon))  {
/*GENERATED*/                    i_88 = (i_138 / i_216);
/*GENERATED*/                    i_91 = (0 / i_216);
/*GENERATED*/                    i_92 = (i_140 / i_216);
/*GENERATED*/                } else  {
/*GENERATED*/                    i_88 = 0;
/*GENERATED*/                    i_91 = 0;
/*GENERATED*/                    i_92 = 0;
/*GENERATED*/                }
/*GENERATED*/                float i_253 = wantedRot.y;
/*GENERATED*/                float i_254 = wantedRot.z;
/*GENERATED*/                float i_221 = (i_253 * 2);
/*GENERATED*/                float i_224 = (i_254 * 2);
/*GENERATED*/                float i_18 = (1 - ((i_253 * i_221) + (i_254 * i_224)));
/*GENERATED*/                float i_20 = ((wantedRot.x * i_224) - (wantedRot.w * i_221));
/*GENERATED*/                float i_129 = 0;
/*GENERATED*/                float i_130 = 0;
/*GENERATED*/                float i_131 = 0;
/*GENERATED*/                float i_238 = (float)(Math.Sqrt(((i_18 * i_18) + (i_20 * i_20))));
/*GENERATED*/                if ((i_238 > Vector3.kEpsilon))  {
/*GENERATED*/                    i_129 = (i_18 / i_238);
/*GENERATED*/                    i_130 = (0 / i_238);
/*GENERATED*/                    i_131 = (i_20 / i_238);
/*GENERATED*/                } else  {
/*GENERATED*/                    i_129 = 0;
/*GENERATED*/                    i_130 = 0;
/*GENERATED*/                    i_131 = 0;
/*GENERATED*/                }
/*GENERATED*/                float i_267 = (inputWantedPos.x - realBodyPos.x);
/*GENERATED*/                float i_268 = (inputWantedPos.y - realBodyPos.y);
/*GENERATED*/                float i_269 = (inputWantedPos.z - realBodyPos.z);
/*GENERATED*/                float i_13 = (float)(Math.Sqrt(((i_267 * i_267) + (i_268 * i_268) + (i_269 * i_269))));
/*GENERATED*/                float i_14 = ((i_13 - 0) / (bodyLenHelpMaxSpeed - 0));
/*GENERATED*/                float i_4 = (((i_14 < 1)) ? (i_14) : (1));
/*GENERATED*/                Quaternion i_17 = Quaternion.AngleAxis(
/*GENERATED*/                    (float)((
/*GENERATED*/                    (
/*GENERATED*/                    (
/*GENERATED*/                    ((i_129 * i_88) + (i_130 * i_91) + (i_131 * i_92)) * 
/*GENERATED*/                    bodyLenHelp * 
/*GENERATED*/                    ((bodyLenHelpAtSpeedOnly) ? ((((0 > i_4)) ? (0) : (i_4))) : (1))) / 
/*GENERATED*/                    Math.PI) * 
/*GENERATED*/                    180)), 
/*GENERATED*/                    up);
/*GENERATED*/                float i_153 = wantedRot.x;
/*GENERATED*/                float i_154 = wantedRot.y;
/*GENERATED*/                float i_155 = wantedRot.z;
/*GENERATED*/                float i_156 = wantedRot.w;
/*GENERATED*/                float i_157 = i_17.x;
/*GENERATED*/                float i_158 = i_17.y;
/*GENERATED*/                float i_159 = i_17.z;
/*GENERATED*/                float i_160 = i_17.w;
/*GENERATED*/                wantedRot = new Quaternion(
/*GENERATED*/                    (((i_156 * i_157) + (i_153 * i_160) + (i_154 * i_159)) - (i_155 * i_158)), 
/*GENERATED*/                    (((i_156 * i_158) + (i_154 * i_160) + (i_155 * i_157)) - (i_153 * i_159)), 
/*GENERATED*/                    (((i_156 * i_159) + (i_155 * i_160) + (i_153 * i_158)) - (i_154 * i_157)), 
/*GENERATED*/                    ((((i_156 * i_160) - (i_153 * i_157)) - (i_154 * i_158)) - (i_155 * i_159)));
/*GENERATED*/            }
/*GENERATED*/            float baseY = 0;
/*GENERATED*/            for (int i = 0; (i < steps.Count); (i)++) baseY = (baseY + steps[i].bestTargetConservativeAbs.y);
/*GENERATED*/            baseY = (baseY / steps.Count);
/*GENERATED*/            float dockedDeviation = 0;
/*GENERATED*/            float airProgress = 0;
/*GENERATED*/            for (int i = 0; (i < steps.Count); (i)++)  {
/*GENERATED*/                Step2 step = steps[i];
/*GENERATED*/                if (!step.dockedState)  {
/*GENERATED*/                    airProgress = (airProgress + step.progress);
/*GENERATED*/                } else  {
/*GENERATED*/                     {
/*GENERATED*/                        float dd = (step.deviation / step.comfortRadius);
/*GENERATED*/                        if ((dd > dockedDeviation))  {
/*GENERATED*/                            dockedDeviation = dd;
/*GENERATED*/                        }
/*GENERATED*/                    }
/*GENERATED*/                }
/*GENERATED*/            }
/*GENERATED*/            float i_166 = (((((dockedDeviation + (airProgress * 0.5f)) - 0) / 1) * (downOnStep - 1)) + 1);
/*GENERATED*/            float i_22 = (((i_166 < downOnStep)) ? (i_166) : (downOnStep));
/*GENERATED*/            float i_23 = (((i_166 < 1)) ? (i_166) : (1));
/*GENERATED*/            float d = (((1 < downOnStep)) ? ((((1 > i_22)) ? (1) : (i_22))) : ((((downOnStep > i_23)) ? (downOnStep) : (i_23))));
/*GENERATED*/            float i_177 = horizontalMotor.distanceToSpeed;
/*GENERATED*/            float i_219 = ((inputWantedPos.x - realBodyPos.x) * i_177);
/*GENERATED*/            float i_232 = ((inputWantedPos.z - realBodyPos.z) * i_177);
/*GENERATED*/            float i_179 = horizontalMotor.maxSpeed;
/*GENERATED*/            float i_180 = (float)(Math.Sqrt(((i_219 * i_219) + (i_232 * i_232))));
/*GENERATED*/            float i_233 = 0;
/*GENERATED*/            float i_235 = 0;
/*GENERATED*/            float i_236 = 0;
/*GENERATED*/            float i_197 = (float)(Math.Sqrt(((i_219 * i_219) + (i_232 * i_232))));
/*GENERATED*/            if ((i_197 > Vector3.kEpsilon))  {
/*GENERATED*/                i_233 = (i_219 / i_197);
/*GENERATED*/                i_235 = (0 / i_197);
/*GENERATED*/                i_236 = (i_232 / i_197);
/*GENERATED*/            } else  {
/*GENERATED*/                i_233 = 0;
/*GENERATED*/                i_235 = 0;
/*GENERATED*/                i_236 = 0;
/*GENERATED*/            }
/*GENERATED*/            realWantedSpeed.x = ((((i_180 > i_179)) ? ((i_233 * i_179)) : (i_219)) + i_319);
/*GENERATED*/            realWantedSpeed.y = (((i_180 > i_179)) ? ((i_235 * i_179)) : (0));
/*GENERATED*/            realWantedSpeed.z = ((((i_180 > i_179)) ? ((i_236 * i_179)) : (i_232)) + i_321);
/*GENERATED*/            float i_300 = (
/*GENERATED*/                (
/*GENERATED*/                ((baseY * (1 - d)) + (inputWantedPos.y * d)) - 
/*GENERATED*/                (
/*GENERATED*/                realBodyPos.y + 
/*GENERATED*/                ((((runJumpTime > 0) && (dockedCount == 1))) ? (((realSpeed.y * runJumpTime) + ((g.y * runJumpTime * runJumpTime) / 2))) : (0)))) * 
/*GENERATED*/                verticalMotor.distanceToSpeed);
/*GENERATED*/            float i_301 = verticalMotor.maxSpeed;
/*GENERATED*/            float i_25 = (((i_300 < i_301)) ? (i_300) : (i_301));
/*GENERATED*/            float i_204 = -i_301;
/*GENERATED*/            float i_302 = ((((((i_204 > i_25)) ? (i_204) : (i_25)) - realSpeed.y) * verticalMotor.speedDifToAccel) + -g.y);
/*GENERATED*/            float i_307 = (verticalMotor.maxAccel * dockedCount);
/*GENERATED*/            float i_27 = (((i_302 < i_307)) ? (i_302) : (i_307));
/*GENERATED*/            float i_208 = -i_307;
/*GENERATED*/            float i_196 = horizontalMotor.speedDifToAccel;
/*GENERATED*/            float i_245 = ((realWantedSpeed.x - realSpeed.x) * i_196);
/*GENERATED*/            float i_248 = ((realWantedSpeed.y - 0) * i_196);
/*GENERATED*/            float i_249 = ((realWantedSpeed.z - realSpeed.z) * i_196);
/*GENERATED*/            float i_198 = (horizontalMotor.maxAccel * dockedCount);
/*GENERATED*/            float i_199 = (float)(Math.Sqrt(((i_245 * i_245) + (i_248 * i_248) + (i_249 * i_249))));
/*GENERATED*/            float i_251 = 0;
/*GENERATED*/            float i_257 = 0;
/*GENERATED*/            float i_260 = 0;
/*GENERATED*/            float i_215 = (float)(Math.Sqrt(((i_245 * i_245) + (i_248 * i_248) + (i_249 * i_249))));
/*GENERATED*/            if ((i_215 > Vector3.kEpsilon))  {
/*GENERATED*/                i_251 = (i_245 / i_215);
/*GENERATED*/                i_257 = (i_248 / i_215);
/*GENERATED*/                i_260 = (i_249 / i_215);
/*GENERATED*/            } else  {
/*GENERATED*/                i_251 = 0;
/*GENERATED*/                i_257 = 0;
/*GENERATED*/                i_260 = 0;
/*GENERATED*/            }
/*GENERATED*/            Vector3 realAccel = new Vector3(
/*GENERATED*/                (((i_199 > i_198)) ? ((i_251 * i_198)) : (i_245)), 
/*GENERATED*/                ((((i_199 > i_198)) ? ((i_257 * i_198)) : (i_248)) + (((i_208 > i_27)) ? (i_208) : (i_27))), 
/*GENERATED*/                (((i_199 > i_198)) ? ((i_260 * i_198)) : (i_249)));
/*GENERATED*/            Vector3 oldImCenterPos = imCenter;
/*GENERATED*/            float i_211 = horizontalMotor.distanceToSpeed;
/*GENERATED*/            float i_264 = ((inputWantedPos.x - imCenter.x) * i_211);
/*GENERATED*/            float i_266 = ((inputWantedPos.z - imCenter.z) * i_211);
/*GENERATED*/            float i_213 = horizontalMotor.maxSpeed;
/*GENERATED*/            float i_214 = (float)(Math.Sqrt(((i_264 * i_264) + (i_266 * i_266))));
/*GENERATED*/            float i_270 = 0;
/*GENERATED*/            float i_271 = 0;
/*GENERATED*/            float i_272 = 0;
/*GENERATED*/            float i_229 = (float)(Math.Sqrt(((i_264 * i_264) + (i_266 * i_266))));
/*GENERATED*/            if ((i_229 > Vector3.kEpsilon))  {
/*GENERATED*/                i_270 = (i_264 / i_229);
/*GENERATED*/                i_271 = (0 / i_229);
/*GENERATED*/                i_272 = (i_266 / i_229);
/*GENERATED*/            } else  {
/*GENERATED*/                i_270 = 0;
/*GENERATED*/                i_271 = 0;
/*GENERATED*/                i_272 = 0;
/*GENERATED*/            }
/*GENERATED*/            float i_220 = horizontalMotor.speedDifToAccel;
/*GENERATED*/            float i_277 = (((((i_214 > i_213)) ? ((i_270 * i_213)) : (i_264)) - imCenterSpeed.x) * i_220);
/*GENERATED*/            float i_281 = (((((i_214 > i_213)) ? ((i_271 * i_213)) : (0)) - 0) * i_220);
/*GENERATED*/            float i_282 = (((((i_214 > i_213)) ? ((i_272 * i_213)) : (i_266)) - imCenterSpeed.z) * i_220);
/*GENERATED*/            float i_222 = (horizontalMotor.maxAccel * dockedCount);
/*GENERATED*/            float i_223 = (float)(Math.Sqrt(((i_277 * i_277) + (i_281 * i_281) + (i_282 * i_282))));
/*GENERATED*/            float i_284 = 0;
/*GENERATED*/            float i_285 = 0;
/*GENERATED*/            float i_286 = 0;
/*GENERATED*/            float i_237 = (float)(Math.Sqrt(((i_277 * i_277) + (i_281 * i_281) + (i_282 * i_282))));
/*GENERATED*/            if ((i_237 > Vector3.kEpsilon))  {
/*GENERATED*/                i_284 = (i_277 / i_237);
/*GENERATED*/                i_285 = (i_281 / i_237);
/*GENERATED*/                i_286 = (i_282 / i_237);
/*GENERATED*/            } else  {
/*GENERATED*/                i_284 = 0;
/*GENERATED*/                i_285 = 0;
/*GENERATED*/                i_286 = 0;
/*GENERATED*/            }
/*GENERATED*/            Vector3 i_226 = imCenterSpeed;
/*GENERATED*/            imCenterSpeed.x = (i_226.x + ((((i_223 > i_222)) ? ((i_284 * i_222)) : (i_277)) * dt));
/*GENERATED*/            imCenterSpeed.y = (i_226.y + ((((i_223 > i_222)) ? ((i_285 * i_222)) : (i_281)) * dt));
/*GENERATED*/            imCenterSpeed.z = (i_226.z + ((((i_223 > i_222)) ? ((i_286 * i_222)) : (i_282)) * dt));
/*GENERATED*/            imCenterSpeed.y = realSpeed.y;
/*GENERATED*/            imCenter.y = realBodyPos.y;
/*GENERATED*/            Vector3 i_230 = imCenter;
/*GENERATED*/            imCenter.x = (i_230.x + (imCenterSpeed.x * dt));
/*GENERATED*/            imCenter.y = (i_230.y + (imCenterSpeed.y * dt));
/*GENERATED*/            imCenter.z = (i_230.z + (imCenterSpeed.z * dt));
/*GENERATED*/            Vector3 i_367 = imCenter;
/*GENERATED*/            imCenter.x = (((imBody.x - imCenter.x) * 0.05f) + i_367.x);
/*GENERATED*/            imCenter.y = (((imBody.y - imCenter.y) * 0.05f) + i_367.y);
/*GENERATED*/            imCenter.z = (((imBody.z - imCenter.z) * 0.05f) + i_367.z);
/*GENERATED*/            Vector3 oldImBodyPos = imBody;
/*GENERATED*/            float i_240 = horizontalMotor.speedDifToAccel;
/*GENERATED*/            float i_290 = ((realWantedSpeed.x - imBodySpeed.x) * i_240);
/*GENERATED*/            float i_291 = ((realWantedSpeed.y - 0) * i_240);
/*GENERATED*/            float i_294 = ((realWantedSpeed.z - imBodySpeed.z) * i_240);
/*GENERATED*/            float i_242 = (horizontalMotor.maxAccel * dockedCount);
/*GENERATED*/            float i_243 = (float)(Math.Sqrt(((i_290 * i_290) + (i_291 * i_291) + (i_294 * i_294))));
/*GENERATED*/            float i_295 = 0;
/*GENERATED*/            float i_296 = 0;
/*GENERATED*/            float i_297 = 0;
/*GENERATED*/            float i_247 = (float)(Math.Sqrt(((i_290 * i_290) + (i_291 * i_291) + (i_294 * i_294))));
/*GENERATED*/            if ((i_247 > Vector3.kEpsilon))  {
/*GENERATED*/                i_295 = (i_290 / i_247);
/*GENERATED*/                i_296 = (i_291 / i_247);
/*GENERATED*/                i_297 = (i_294 / i_247);
/*GENERATED*/            } else  {
/*GENERATED*/                i_295 = 0;
/*GENERATED*/                i_296 = 0;
/*GENERATED*/                i_297 = 0;
/*GENERATED*/            }
/*GENERATED*/            Vector3 i_246 = imBodySpeed;
/*GENERATED*/            imBodySpeed.x = (i_246.x + ((((i_243 > i_242)) ? ((i_295 * i_242)) : (i_290)) * dt));
/*GENERATED*/            imBodySpeed.y = (i_246.y + ((((i_243 > i_242)) ? ((i_296 * i_242)) : (i_291)) * dt));
/*GENERATED*/            imBodySpeed.z = (i_246.z + ((((i_243 > i_242)) ? ((i_297 * i_242)) : (i_294)) * dt));
/*GENERATED*/            Vector3 i_250 = imBody;
/*GENERATED*/            imBody.x = (i_250.x + (imBodySpeed.x * dt));
/*GENERATED*/            imBody.y = (i_250.y + (imBodySpeed.y * dt));
/*GENERATED*/            imBody.z = (i_250.z + (imBodySpeed.z * dt));
/*GENERATED*/            float i_362 = ((realBodyPos.x - imBody.x) * 0.1f);
/*GENERATED*/            float i_363 = ((realBodyPos.y - imBody.y) * 0.1f);
/*GENERATED*/            float i_364 = ((realBodyPos.z - imBody.z) * 0.1f);
/*GENERATED*/            Vector3 i_256 = imBody;
/*GENERATED*/            imBody.x = (i_256.x + i_362);
/*GENERATED*/            imBody.y = (i_256.y + i_363);
/*GENERATED*/            imBody.z = (i_256.z + i_364);
/*GENERATED*/            Vector3 i_258 = imCenter;
/*GENERATED*/            imCenter.x = (i_258.x + i_362);
/*GENERATED*/            imCenter.y = (i_258.y + i_363);
/*GENERATED*/            imCenter.z = (i_258.z + i_364);
/*GENERATED*/            imBodySpeed.x = ((imBody.x - oldImBodyPos.x) / dt);
/*GENERATED*/            imBodySpeed.y = ((imBody.y - oldImBodyPos.y) / dt);
/*GENERATED*/            imBodySpeed.z = ((imBody.z - oldImBodyPos.z) / dt);
/*GENERATED*/            imActualCenterSpeed.x = ((imCenter.x - oldImCenterPos.x) / dt);
/*GENERATED*/            imActualCenterSpeed.y = ((imCenter.y - oldImCenterPos.y) / dt);
/*GENERATED*/            imActualCenterSpeed.z = ((imCenter.z - oldImCenterPos.z) / dt);
/*GENERATED*/            float i_399 = (imBody.x - realBodyPos.x);
/*GENERATED*/            float i_400 = (imBody.y - realBodyPos.y);
/*GENERATED*/            float i_401 = (imBody.z - realBodyPos.z);
/*GENERATED*/            float i_45 = (float)(Math.Sqrt(((i_399 * i_399) + (i_400 * i_400) + (i_401 * i_401))));
/*GENERATED*/            if ((i_45 > 5))  {
/*GENERATED*/                imCenter = realBodyPos;
/*GENERATED*/                imBody = realBodyPos;
/*GENERATED*/                imCenterSpeed = realSpeed;
/*GENERATED*/                imBodySpeed = realSpeed;
/*GENERATED*/            }
/*GENERATED*/            float i_404 = (imCenter.x - imBody.x);
/*GENERATED*/            float i_405 = (imCenter.y - imBody.y);
/*GENERATED*/            float i_406 = (imCenter.z - imBody.z);
/*GENERATED*/            float i_46 = (float)(Math.Sqrt(((i_404 * i_404) + (i_405 * i_405) + (i_406 * i_406))));
/*GENERATED*/            if ((i_46 > (cogAccel * 0.3f)))  {
/*GENERATED*/                imCenter = imBody;
/*GENERATED*/                imCenterSpeed = imBodySpeed;
/*GENERATED*/            }
/*GENERATED*/            float i_275 = horizontalMotor.distanceToSpeed;
/*GENERATED*/            float i_306 = (imActualCenterSpeed.x - ((inputWantedPos.x - imCenter.x) * i_275));
/*GENERATED*/            float i_308 = (imActualCenterSpeed.y - ((inputWantedPos.y - imCenter.y) * i_275));
/*GENERATED*/            float i_309 = (imActualCenterSpeed.z - ((inputWantedPos.z - imCenter.z) * i_275));
/*GENERATED*/            float i_310 = i_306;
/*GENERATED*/            float i_315 = i_308;
/*GENERATED*/            float i_316 = i_309;
/*GENERATED*/            float i_279 = horizontalMotor.maxSpeed;
/*GENERATED*/            float i_280 = (float)(Math.Sqrt(((i_310 * i_310) + (i_315 * i_315) + (i_316 * i_316))));
/*GENERATED*/            float i_317 = 0;
/*GENERATED*/            float i_318 = 0;
/*GENERATED*/            float i_323 = 0;
/*GENERATED*/            float i_259 = (float)(Math.Sqrt(((i_310 * i_310) + (i_315 * i_315) + (i_316 * i_316))));
/*GENERATED*/            if ((i_259 > Vector3.kEpsilon))  {
/*GENERATED*/                i_317 = (i_310 / i_259);
/*GENERATED*/                i_318 = (i_315 / i_259);
/*GENERATED*/                i_323 = (i_316 / i_259);
/*GENERATED*/            } else  {
/*GENERATED*/                i_317 = 0;
/*GENERATED*/                i_318 = 0;
/*GENERATED*/                i_323 = 0;
/*GENERATED*/            }
/*GENERATED*/            i_306 = (((i_280 > i_279)) ? ((i_317 * i_279)) : (i_310));
/*GENERATED*/            i_308 = (((i_280 > i_279)) ? ((i_318 * i_279)) : (i_315));
/*GENERATED*/            i_309 = (((i_280 > i_279)) ? ((i_323 * i_279)) : (i_316));
/*GENERATED*/            float i_471 = 0;
/*GENERATED*/            float i_472 = 0;
/*GENERATED*/            float i_473 = 0;
/*GENERATED*/            float i_411 = (float)(Math.Sqrt(((i_319 * i_319) + (i_320 * i_320) + (i_321 * i_321))));
/*GENERATED*/            if ((i_411 > Vector3.kEpsilon))  {
/*GENERATED*/                i_471 = (i_319 / i_411);
/*GENERATED*/                i_472 = (i_320 / i_411);
/*GENERATED*/                i_473 = (i_321 / i_411);
/*GENERATED*/            } else  {
/*GENERATED*/                i_471 = 0;
/*GENERATED*/                i_472 = 0;
/*GENERATED*/                i_473 = 0;
/*GENERATED*/            }
/*GENERATED*/            float adLen = (float)(Math.Sqrt(((i_319 * i_319) + (i_320 * i_320) + (i_321 * i_321))));
/*GENERATED*/            float proj = ((i_306 * i_471) + (i_308 * i_472) + (i_309 * i_473));
/*GENERATED*/            if ((proj > adLen))  {
/*GENERATED*/                proj = (proj - adLen);
/*GENERATED*/            } else  {
/*GENERATED*/                if ((proj < -adLen))  {
/*GENERATED*/                    proj = (proj + adLen);
/*GENERATED*/                } else  {
/*GENERATED*/                    proj = 0;
/*GENERATED*/                }
/*GENERATED*/            }
/*GENERATED*/            float i_42 = ((i_471 * i_306) + (i_472 * i_308) + (i_473 * i_309));
/*GENERATED*/            i_306 = ((i_306 - (i_471 * i_42)) + (i_471 * proj));
/*GENERATED*/            i_308 = ((i_308 - (i_472 * i_42)) + (i_472 * proj));
/*GENERATED*/            i_309 = ((i_309 - (i_473 * i_42)) + (i_473 * proj));
/*GENERATED*/            float i_292 = (midLen * lackOfSpeedCompensation);
/*GENERATED*/            float i_293 = (float)(Math.Sqrt(((i_306 * i_306) + (i_308 * i_308) + (i_309 * i_309))));
/*GENERATED*/            float i_484 = 0;
/*GENERATED*/            float i_489 = 0;
/*GENERATED*/            float i_492 = 0;
/*GENERATED*/            float i_283 = (float)(Math.Sqrt(((i_306 * i_306) + (i_308 * i_308) + (i_309 * i_309))));
/*GENERATED*/            if ((i_283 > Vector3.kEpsilon))  {
/*GENERATED*/                i_484 = (i_306 / i_283);
/*GENERATED*/                i_489 = (i_308 / i_283);
/*GENERATED*/                i_492 = (i_309 / i_283);
/*GENERATED*/            } else  {
/*GENERATED*/                i_484 = 0;
/*GENERATED*/                i_489 = 0;
/*GENERATED*/                i_492 = 0;
/*GENERATED*/            }
/*GENERATED*/            Vector3 i_429 = speedLack;
/*GENERATED*/            speedLack.x = ((((((i_293 > i_292)) ? ((i_484 * i_292)) : (i_306)) - speedLack.x) * 0.1f) + i_429.x);
/*GENERATED*/            speedLack.y = ((((((i_293 > i_292)) ? ((i_489 * i_292)) : (i_308)) - speedLack.y) * 0.1f) + i_429.y);
/*GENERATED*/            speedLack.z = ((((((i_293 > i_292)) ? ((i_492 * i_292)) : (i_309)) - speedLack.z) * 0.1f) + i_429.z);
/*GENERATED*/            speedLack.y = 0;
/*GENERATED*/            virtualForLegs.x = (imCenter.x + speedLack.x);
/*GENERATED*/            virtualForLegs.y = (imCenter.y + speedLack.y);
/*GENERATED*/            virtualForLegs.z = (imCenter.z + speedLack.z);
/*GENERATED*/            if ((realAccel.y > 0))  {
/*GENERATED*/                resultAcceleration = realAccel;
/*GENERATED*/            } else  {
/*GENERATED*/                resultAcceleration = new Vector3();
/*GENERATED*/            }
/*GENERATED*/            float i_303 = ((float)(dockedCount) / steps.Count);
/*GENERATED*/            float i_449 = -realBodyRot.x;
/*GENERATED*/            float i_452 = -realBodyRot.y;
/*GENERATED*/            float i_453 = -realBodyRot.z;
/*GENERATED*/            float i_454 = realBodyRot.w;
/*GENERATED*/            float i_455 = wantedRot.x;
/*GENERATED*/            float i_456 = wantedRot.y;
/*GENERATED*/            float i_469 = wantedRot.z;
/*GENERATED*/            float i_470 = wantedRot.w;
/*GENERATED*/            float i_475 = (((i_470 * i_449) + (i_455 * i_454) + (i_456 * i_453)) - (i_469 * i_452));
/*GENERATED*/            float i_476 = (((i_470 * i_452) + (i_456 * i_454) + (i_469 * i_449)) - (i_455 * i_453));
/*GENERATED*/            float i_477 = (((i_470 * i_453) + (i_469 * i_454) + (i_455 * i_452)) - (i_456 * i_449));
/*GENERATED*/            float i_478 = ((((i_470 * i_454) - (i_455 * i_449)) - (i_456 * i_452)) - (i_469 * i_453));
/*GENERATED*/            if ((i_478 < 0))  {
/*GENERATED*/                float i_434 = -1;
/*GENERATED*/                i_475 = (i_475 * i_434);
/*GENERATED*/                i_476 = (i_476 * i_434);
/*GENERATED*/                i_477 = (i_477 * i_434);
/*GENERATED*/                i_478 = (i_478 * i_434);
/*GENERATED*/            }
/*GENERATED*/            float i_441 = rotationMotor.distanceToSpeed;
/*GENERATED*/            float i_80 = (i_475 * i_441);
/*GENERATED*/            float i_81 = (i_476 * i_441);
/*GENERATED*/            float i_82 = (i_477 * i_441);
/*GENERATED*/            float i_443 = rotationMotor.maxSpeed;
/*GENERATED*/            float i_444 = (float)(Math.Sqrt(((i_80 * i_80) + (i_81 * i_81) + (i_82 * i_82))));
/*GENERATED*/            float i_83 = 0;
/*GENERATED*/            float i_84 = 0;
/*GENERATED*/            float i_85 = 0;
/*GENERATED*/            float i_205 = (float)(Math.Sqrt(((i_80 * i_80) + (i_81 * i_81) + (i_82 * i_82))));
/*GENERATED*/            if ((i_205 > Vector3.kEpsilon))  {
/*GENERATED*/                i_83 = (i_80 / i_205);
/*GENERATED*/                i_84 = (i_81 / i_205);
/*GENERATED*/                i_85 = (i_82 / i_205);
/*GENERATED*/            } else  {
/*GENERATED*/                i_83 = 0;
/*GENERATED*/                i_84 = 0;
/*GENERATED*/                i_85 = 0;
/*GENERATED*/            }
/*GENERATED*/            float i_448 = rotationMotor.speedDifToAccel;
/*GENERATED*/            Vector3 i_133 = new Vector3(
/*GENERATED*/                (((((i_444 > i_443)) ? ((i_83 * i_443)) : (i_80)) - realBodyAngularSpeed.x) * i_448), 
/*GENERATED*/                (((((i_444 > i_443)) ? ((i_84 * i_443)) : (i_81)) - realBodyAngularSpeed.y) * i_448), 
/*GENERATED*/                (((((i_444 > i_443)) ? ((i_85 * i_443)) : (i_82)) - realBodyAngularSpeed.z) * i_448));
/*GENERATED*/            float i_450 = (rotationMotor.maxAccel * i_303);
/*GENERATED*/            float i_514 = i_133.x;
/*GENERATED*/            float i_515 = i_133.y;
/*GENERATED*/            float i_516 = i_133.z;
/*GENERATED*/            float i_451 = (float)(Math.Sqrt(((i_514 * i_514) + (i_515 * i_515) + (i_516 * i_516))));
/*GENERATED*/            float i_95 = 0;
/*GENERATED*/            float i_102 = 0;
/*GENERATED*/            float i_103 = 0;
/*GENERATED*/            float i_212 = (float)(Math.Sqrt(((i_514 * i_514) + (i_515 * i_515) + (i_516 * i_516))));
/*GENERATED*/            if ((i_212 > Vector3.kEpsilon))  {
/*GENERATED*/                i_95 = (i_133.x / i_212);
/*GENERATED*/                i_102 = (i_133.y / i_212);
/*GENERATED*/                i_103 = (i_133.z / i_212);
/*GENERATED*/            } else  {
/*GENERATED*/                i_95 = 0;
/*GENERATED*/                i_102 = 0;
/*GENERATED*/                i_103 = 0;
/*GENERATED*/            }
/*GENERATED*/            Vector3 i_48 = new Vector3((i_95 * i_450), (i_102 * i_450), (i_103 * i_450));
/*GENERATED*/            resultRotAcceleration = (((i_451 > i_450)) ? (i_48) : (i_133));
/*GENERATED*/            if (doTickHip)  {
/*GENERATED*/                if (((left != null) && (right != null)))  {
/*GENERATED*/                    calcHipLenHelp();
/*GENERATED*/                }
/*GENERATED*/                float i_311 = -realBodyRot.x;
/*GENERATED*/                float i_312 = -realBodyRot.y;
/*GENERATED*/                float i_313 = -realBodyRot.z;
/*GENERATED*/                float i_314 = realBodyRot.w;
/*GENERATED*/                Quaternion i_52 = new Quaternion((
/*GENERATED*/                    ((wantedHipRot.w * i_311) + (wantedHipRot.x * i_314) + (wantedHipRot.y * i_313)) - 
/*GENERATED*/                    (wantedHipRot.z * i_312)), (
/*GENERATED*/                    ((wantedHipRot.w * i_312) + (wantedHipRot.y * i_314) + (wantedHipRot.z * i_311)) - 
/*GENERATED*/                    (wantedHipRot.x * i_313)), (
/*GENERATED*/                    ((wantedHipRot.w * i_313) + (wantedHipRot.z * i_314) + (wantedHipRot.x * i_312)) - 
/*GENERATED*/                    (wantedHipRot.y * i_311)), (
/*GENERATED*/                    (((wantedHipRot.w * i_314) - (wantedHipRot.x * i_311)) - (wantedHipRot.y * i_312)) - 
/*GENERATED*/                    (wantedHipRot.z * i_313)));
/*GENERATED*/                slowLocalHipRot = Quaternion.Lerp(slowLocalHipRot, i_52, 0.1f);
/*GENERATED*/                float i_457 = (realBodyRot.x * 2);
/*GENERATED*/                float i_458 = (realBodyRot.y * 2);
/*GENERATED*/                float i_459 = (realBodyRot.z * 2);
/*GENERATED*/                float i_460 = (realBodyRot.x * i_457);
/*GENERATED*/                float i_461 = (realBodyRot.y * i_458);
/*GENERATED*/                float i_462 = (realBodyRot.z * i_459);
/*GENERATED*/                float i_463 = (realBodyRot.x * i_458);
/*GENERATED*/                float i_464 = (realBodyRot.x * i_459);
/*GENERATED*/                float i_465 = (realBodyRot.y * i_459);
/*GENERATED*/                float i_466 = (realBodyRot.w * i_457);
/*GENERATED*/                float i_467 = (realBodyRot.w * i_458);
/*GENERATED*/                float i_468 = (realBodyRot.w * i_459);
/*GENERATED*/                hipPosAbs.x = (
/*GENERATED*/                    (
/*GENERATED*/                    ((1 - (i_461 + i_462)) * hipPosRel.x) + 
/*GENERATED*/                    ((i_463 - i_468) * hipPosRel.y) + 
/*GENERATED*/                    ((i_464 + i_467) * hipPosRel.z)) + 
/*GENERATED*/                    realBodyPos.x);
/*GENERATED*/                hipPosAbs.y = (
/*GENERATED*/                    (
/*GENERATED*/                    ((i_463 + i_468) * hipPosRel.x) + 
/*GENERATED*/                    ((1 - (i_460 + i_462)) * hipPosRel.y) + 
/*GENERATED*/                    ((i_465 - i_466) * hipPosRel.z)) + 
/*GENERATED*/                    realBodyPos.y);
/*GENERATED*/                hipPosAbs.z = (
/*GENERATED*/                    (
/*GENERATED*/                    ((i_464 - i_467) * hipPosRel.x) + 
/*GENERATED*/                    ((i_465 + i_466) * hipPosRel.y) + 
/*GENERATED*/                    ((1 - (i_460 + i_461)) * hipPosRel.z)) + 
/*GENERATED*/                    realBodyPos.z);
/*GENERATED*/                if ((hipFlexibility == 0))  {
/*GENERATED*/                    hipRotAbs = realBodyRot;
/*GENERATED*/                } else  {
/*GENERATED*/                    Quaternion i_54 = new Quaternion((
/*GENERATED*/                        (
/*GENERATED*/                        (slowLocalHipRot.w * realBodyRot.x) + 
/*GENERATED*/                        (slowLocalHipRot.x * realBodyRot.w) + 
/*GENERATED*/                        (slowLocalHipRot.y * realBodyRot.z)) - 
/*GENERATED*/                        (slowLocalHipRot.z * realBodyRot.y)), (
/*GENERATED*/                        (
/*GENERATED*/                        (slowLocalHipRot.w * realBodyRot.y) + 
/*GENERATED*/                        (slowLocalHipRot.y * realBodyRot.w) + 
/*GENERATED*/                        (slowLocalHipRot.z * realBodyRot.x)) - 
/*GENERATED*/                        (slowLocalHipRot.x * realBodyRot.z)), (
/*GENERATED*/                        (
/*GENERATED*/                        (slowLocalHipRot.w * realBodyRot.z) + 
/*GENERATED*/                        (slowLocalHipRot.z * realBodyRot.w) + 
/*GENERATED*/                        (slowLocalHipRot.x * realBodyRot.y)) - 
/*GENERATED*/                        (slowLocalHipRot.y * realBodyRot.x)), (
/*GENERATED*/                        (
/*GENERATED*/                        ((slowLocalHipRot.w * realBodyRot.w) - (slowLocalHipRot.x * realBodyRot.x)) - 
/*GENERATED*/                        (slowLocalHipRot.y * realBodyRot.y)) - 
/*GENERATED*/                        (slowLocalHipRot.z * realBodyRot.z)));
/*GENERATED*/                    hipRotAbs = Quaternion.Lerp(realBodyRot, i_54, hipFlexibility);
/*GENERATED*/                }
/*GENERATED*/            }
/*GENERATED*/        }

        Quaternion oldHipLenHelp = Quaternion.identity;

/*GENERATED*/        [Optimize]
/*GENERATED*/        void calcHipLenHelp() {
/*GENERATED*/            if ((steps.Count < 2))  {
/*GENERATED*/                return ;
/*GENERATED*/            }
/*GENERATED*/            Step2 left = steps[leadingLegLeft];
/*GENERATED*/            Step2 right = steps[leadingLegRight];
/*GENERATED*/            Vector3 leg1 = this.surfaceDetector.detect(left.posAbs, new Vector3(0, 1, 0));
/*GENERATED*/            Vector3 leg2 = this.surfaceDetector.detect(right.posAbs, new Vector3(0, 1, 0));
/*GENERATED*/            Vector3 i_1 = this.surfaceDetector.detect(left.basisAbs, new Vector3(0, 1, 0));
/*GENERATED*/            Vector3 i_15 = left.posAbs;
/*GENERATED*/            float i_12 = (i_1.x - i_15.x);
/*GENERATED*/            float i_14 = (i_1.y - i_15.y);
/*GENERATED*/            float i_16 = (i_1.z - i_15.z);
/*GENERATED*/            float i_2 = (float)(Math.Sqrt(((i_12 * i_12) + (i_14 * i_14) + (i_16 * i_16))));
/*GENERATED*/            float d1 = (i_2 + (0.1f * midLen));
/*GENERATED*/            Vector3 i_3 = this.surfaceDetector.detect(right.basisAbs, new Vector3(0, 1, 0));
/*GENERATED*/            Vector3 i_19 = right.posAbs;
/*GENERATED*/            float i_24 = (i_3.x - i_19.x);
/*GENERATED*/            float i_28 = (i_3.y - i_19.y);
/*GENERATED*/            float i_29 = (i_3.z - i_19.z);
/*GENERATED*/            float i_4 = (float)(Math.Sqrt(((i_24 * i_24) + (i_28 * i_28) + (i_29 * i_29))));
/*GENERATED*/            float d2 = (i_4 + (0.1f * midLen));
/*GENERATED*/            if (!left.dockedState)  {
/*GENERATED*/                d1 = (d1 - midLen);
/*GENERATED*/            }
/*GENERATED*/            if (!right.dockedState)  {
/*GENERATED*/                d2 = (d2 - midLen);
/*GENERATED*/            }
/*GENERATED*/            float i_21 = (1 - (d1 / (d1 + d2)));
/*GENERATED*/            float i_25 = (1 - (d2 / (d1 + d2)));
/*GENERATED*/            float i_113 = ((leg1.x + (up.x * i_21)) - (leg2.x + (up.x * i_25)));
/*GENERATED*/            float i_114 = ((leg1.y + (up.y * i_21)) - (leg2.y + (up.y * i_25)));
/*GENERATED*/            float i_115 = ((leg1.z + (up.z * i_21)) - (leg2.z + (up.z * i_25)));
/*GENERATED*/            Vector3 i_31 = up;
/*GENERATED*/            float i_116 = i_113;
/*GENERATED*/            float i_117 = i_114;
/*GENERATED*/            float i_118 = i_115;
/*GENERATED*/            float i_35 = (float)(Math.Sqrt(((i_116 * i_116) + (i_117 * i_117) + (i_118 * i_118))));
/*GENERATED*/            if ((i_35 > Vector3.kEpsilon))  {
/*GENERATED*/                i_113 = (i_116 / i_35);
/*GENERATED*/                i_114 = (i_117 / i_35);
/*GENERATED*/                i_115 = (i_118 / i_35);
/*GENERATED*/            } else  {
/*GENERATED*/                i_113 = 0;
/*GENERATED*/                i_114 = 0;
/*GENERATED*/                i_115 = 0;
/*GENERATED*/            }
/*GENERATED*/            float i_87 = i_31.x;
/*GENERATED*/            float i_88 = i_31.y;
/*GENERATED*/            float i_89 = i_31.z;
/*GENERATED*/            float i_122 = ((i_88 * i_115) - (i_89 * i_114));
/*GENERATED*/            float i_123 = ((i_89 * i_113) - (i_87 * i_115));
/*GENERATED*/            float i_124 = ((i_87 * i_114) - (i_88 * i_113));
/*GENERATED*/            float i_125 = 0;
/*GENERATED*/            float i_126 = 0;
/*GENERATED*/            float i_127 = 0;
/*GENERATED*/            float i_45 = (float)(Math.Sqrt(((i_122 * i_122) + (i_123 * i_123) + (i_124 * i_124))));
/*GENERATED*/            if ((i_45 > Vector3.kEpsilon))  {
/*GENERATED*/                i_125 = (i_122 / i_45);
/*GENERATED*/                i_126 = (i_123 / i_45);
/*GENERATED*/                i_127 = (i_124 / i_45);
/*GENERATED*/            } else  {
/*GENERATED*/                i_125 = 0;
/*GENERATED*/                i_126 = 0;
/*GENERATED*/                i_127 = 0;
/*GENERATED*/            }
/*GENERATED*/            float i_131 = ((i_114 * i_127) - (i_115 * i_126));
/*GENERATED*/            float i_132 = ((i_115 * i_125) - (i_113 * i_127));
/*GENERATED*/            float i_133 = ((i_113 * i_126) - (i_114 * i_125));
/*GENERATED*/            float i_84 = (float)(Math.Sqrt(((i_131 * i_131) + (i_132 * i_132) + (i_133 * i_133))));
/*GENERATED*/            if ((i_84 > Vector3.kEpsilon))  {
/*GENERATED*/                i_31 = new Vector3((i_131 / i_84), (i_132 / i_84), (i_133 / i_84));
/*GENERATED*/            } else  {
/*GENERATED*/                i_31 = new Vector3(0, 0, 0);
/*GENERATED*/            }
/*GENERATED*/            Quaternion i_9;
/*GENERATED*/            Vector3 i_67 = new Vector3(i_113, i_114, i_115);
/*GENERATED*/            Vector3 i_68 = new Vector3(i_31.x, i_31.y, i_31.z);
/*GENERATED*/            float i_137 = i_67.x;
/*GENERATED*/            float i_138 = i_67.y;
/*GENERATED*/            float i_139 = i_67.z;
/*GENERATED*/            float i_18 = (float)(Math.Sqrt(((i_137 * i_137) + (i_138 * i_138) + (i_139 * i_139))));
/*GENERATED*/            float i_140 = i_68.x;
/*GENERATED*/            float i_141 = i_68.y;
/*GENERATED*/            float i_142 = i_68.z;
/*GENERATED*/            float i_20 = (float)(Math.Sqrt(((i_140 * i_140) + (i_141 * i_141) + (i_142 * i_142))));
/*GENERATED*/            if (((i_18 < 1.0E-4f) || (i_20 < 1.0E-4f)))  {
/*GENERATED*/                i_9 = new Quaternion(0, 0, 0, 1);
/*GENERATED*/            } else  {
/*GENERATED*/                i_9 = Quaternion.LookRotation(i_67, i_68);
/*GENERATED*/            }
/*GENERATED*/            oldHipLenHelp = Quaternion.Lerp(oldHipLenHelp, i_9, 0.2f);
/*GENERATED*/            wantedHipRot = Quaternion.Lerp(wantedHipRot, oldHipLenHelp, 0.8f);
/*GENERATED*/        }

        [HideInInspector] public float emphasis;
        public Vector3 realWantedSpeed;

        public virtual void tickSteps(float dt) {
            Step2 right = (((leadingLegRight < steps.Count)) ? (steps[leadingLegRight]) : (null));
            Step2 left = (((leadingLegLeft < steps.Count)) ? (steps[leadingLegLeft]) : (null));
            if ((right != null))  {
                right.additionalDisplacement = new Vector3(-emphasis, 0, 0);
            }
            for (int stepIndex = 0; (stepIndex < steps.Count); (stepIndex)++)  {
                Step2 step = steps[stepIndex];
                float hDif = MyMath.clamp(((step.bestTargetProgressiveAbs.y - (step.posAbs.y + step.lastDockedAtLocal.y)) / step.maxLen), -1, 1);
                step.undockHDif = (1 + Math.Max(-0.8f, (((hDif > 0)) ? ((hDif * 5)) : (hDif))));
                 {
                    float value = (-1 + Math.Min(1, step.landTime));
                    step.fromAbove += value;
                    if (collectSteppingHistory)  {
                        step.paramHistory.setValue(HistoryInfoBean.lt, value);
                    }
                }
                float restTime = 0.5f;
                if ((step.dockedState && (step.landTime < restTime)))  {
                    float value = ((-1 + (step.landTime / restTime)) * 5);
                    step.fromAbove += value;
                    if (collectSteppingHistory)  {
                        step.paramHistory.setValue(HistoryInfoBean.lt2, value);
                    }
                }
                if (!step.dockedState)  {
                    for (int index = 0; (index < step.affectedByProgress.Count); (index)++)  {
                        StepNeuro<Step2> affected = step.affectedByProgress[index];
                        float value = (affected.add + (affected.mul * step.progress));
                        affected.leg.fromAbove += value;
                        if (collectSteppingHistory)  {
                            affected.leg.paramHistory.setValue(affected.desc, value);
                        }
                    }
                } else  {
                     {
                        for (int index = 0; (index < step.affectedByDeviation.Count); (index)++)  {
                            StepNeuro<Step2> affected = step.affectedByDeviation[index];
                            float value = (affected.add + (affected.mul * step.deviation));
                            affected.leg.fromAbove += value;
                            if (collectSteppingHistory)  {
                                affected.leg.paramHistory.setValue(affected.desc, value);
                            }
                        }
                    }
                }
            }
            if (((left != null) && (right != null)))  {
                left.forbidHalf = bipedalForbidPlacement;
                right.forbidHalf = bipedalForbidPlacement;
                if (bipedalForbidPlacement)  {
                    left.forbidHalfPos = right.posAbs;
                    right.forbidHalfPos = left.posAbs;
                    left.forbidHalfDir = left.basisAbs.sub(right.basisAbs).withSetY(0).normalized();
                    right.forbidHalfDir = -left.forbidHalfDir;
                }
                if (((forceBipedalEarlyStep && right.dockedState) && left.dockedState))  {
                    Vector3 zeroSpeed = imCenterSpeed.withSetY(0);
                    if ((zeroSpeed.length() > (0.2f * midLen)))  {
                        float sRight = right.posAbs.sub(realBodyPos).scalarProduct(zeroSpeed);
                        float sLeft = left.posAbs.sub(realBodyPos).scalarProduct(zeroSpeed);
                        if (((sRight < 0) && (sLeft < 0)))  {
                            left.fromAbove -= (sLeft / midLen);
                            if (collectSteppingHistory)  {
                                left.paramHistory.setValue(HistoryInfoBean.bipedEarlyStep, (-sLeft / midLen));
                            }
                            right.fromAbove -= (sRight / midLen);
                            if (collectSteppingHistory)  {
                                right.paramHistory.setValue(HistoryInfoBean.bipedEarlyStep, (-sRight / midLen));
                            }
                        }
                    }
                }
            }
            if (collectSteppingHistory)  {
                foreach (Step2 step in steps) {
                    step.paramHistory.setValue(HistoryInfoBean.fromAbove, step.fromAbove);
                }
            }
            float biggestFromAbove = 0;
            Step2 biggestStep = null;
            for (int i = 0; (i < steps.Count); (i)++)  {
                Step2 step = steps[i];
                if ((step.dockedState && (step.fromAbove > biggestFromAbove)))  {
                    biggestFromAbove = step.fromAbove;
                    biggestStep = step;
                }
            }
            if ((biggestStep != null))  {
                biggestStep.beginStep(1);
            }
            for (int i = 0; (i < steps.Count); (i)++)  {
                MoveenSkelBase skel = legSkel[i];
                Step2 step = steps[i];
                step.tick(dt);
                if ((skel != null))  {
                    skel.setTarget(step.posAbs, step.footOrientation);
                    skel.tick(dt);
                    step.comfortFromSkel = skel.comfort;
                    step.posAbs = skel.limitedResultTarget;
                } else  {
                     {
                    }
                }
            }
        }
        void calcAbs(float dt) {
            float bodySpeedForLeg = Math.Min(horizontalMotor.maxSpeed, Math.Max(realSpeed.length(), (realBodyPos - inputWantedPos).length()));
            for (int i = 0; (i < steps.Count); (i)++)  {
                Step2 step = steps[i];
                step.g = g;
                step.basisAbs = step.thisTransform.position;
                step.projectedRot = projectedRot;
                step.legSpeed = MyMath.max(
                    0, 
                    step.stepSpeedMin, 
                    (bodySpeedForLeg * step.stepSpeedBodySpeedMul), 
                    (realBodyAngularSpeed.length() * step.stepSpeedBodyRotSpeedMul));
                step.bodyPos = imCenter;
                step.bodyRot = realBodyRot;
                step.bodySpeed = imActualCenterSpeed;
                step.calcAbs(dt, virtualForLegs, inputWantedRot);
                step.fromAbove = -1;
            }
        }
        public virtual void reset(Vector3 pos, Quaternion rot) {
            inputWantedPos = pos;
            inputWantedRot = rot;
            realBodyPos = pos;
            realBodyRot = rot;
            hipPosAbs = (realBodyRot.rotate(hipPosRel) + realBodyPos);
            hipRotAbs = realBodyRot;
            imCenter = realBodyPos;
            imBody = realBodyPos;
            for (int index = 0; (index < steps.Count); (index)++)  {
                steps[index].reset(pos, rot);
            }
        }
        public virtual Vector3 project(Vector3 input) {
            return surfaceDetector.detect(input, Vector3.up);
        }

    }
}

